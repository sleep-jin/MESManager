using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace MesManger
{
    /// <summary>常规 PLC 点位读取委托。</summary>
    public delegate Task<object> PlcReadDelegate(string address, string type, CancellationToken ct = default);

    /// <summary>定长 PLC 字符串读取委托（如读取 SN）。</summary>
    public delegate Task<string> PlcReadStringDelegate(string address, int length, CancellationToken ct = default);

    /// <summary>单次 PLC 点位读取结果。</summary>
    public class PlcReadResult
    {
        public bool Success { get; set; }
        public object Value { get; set; }
        public string Error { get; set; }

        public static PlcReadResult Ok(object value)
        {
            return new PlcReadResult { Success = true, Value = value, Error = null };
        }

        public static PlcReadResult Fail(string error)
        {
            return new PlcReadResult { Success = false, Value = null, Error = error };
        }
    }

    /// <summary>PLC 只读访问服务，支持常规读取、定长字符串读取与日志输出。</summary>
    public class PlcAccessService
    {
        private readonly object _lock = new object(); // 保护委托引用的线程锁
        /// <summary>常规 PLC 点位读取委托。</summary>
        private PlcReadDelegate _readFunc;
        /// <summary>定长 PLC 字符串读取委托。</summary>
        private PlcReadStringDelegate _readStringFunc;
        /// <summary>
        /// 注入委托，创建实例。
        /// </summary>
        /// <param name="readFunc">常规点位读取委托。</param>
        /// <param name="readStringFunc">定长字符串读取委托。</param>
        public PlcAccessService(PlcReadDelegate readFunc = null, PlcReadStringDelegate readStringFunc = null)
        {
            _readFunc = readFunc;
            _readStringFunc = readStringFunc;
        }

        /// <summary>是否已配置常规读取委托。</summary>
        public bool CanRead
        {
            get
            {
                lock (_lock)
                {
                    return _readFunc != null;
                }
            }
        }

        /// <summary>是否已配置字符串读取委托。</summary>
        public bool CanReadString
        {
            get
            {
                lock (_lock)
                {
                    return _readStringFunc != null;
                }
            }
        }

        /// <summary>更新委托；传入 null 时保留原有委托。</summary>
        public void UpdateDelegates(PlcReadDelegate readFunc, PlcReadStringDelegate readStringFunc = null)
        {
            lock (_lock)
            {
                if (readFunc != null)
                {
                    _readFunc = readFunc;
                }
                if (readStringFunc != null)
                {
                    _readStringFunc = readStringFunc;
                }
            }
        }
        private void GetSnapshot(out PlcReadDelegate readFunc, out PlcReadStringDelegate readStringFunc)
        {
            lock (_lock)
            {
                readFunc = _readFunc;
                readStringFunc = _readStringFunc;
            }
        }

        private async Task WriteLogAsync(string message, CancellationToken ct)
        {
            PlcReadDelegate readFunc;
            PlcReadStringDelegate readStringFunc;
            GetSnapshot(out readFunc, out readStringFunc);
        }

        /// <summary>异步读取 PLC 点位，并按 targetType 转换；传入正数 stringLength 时走字符串读取委托。</summary>
        public async Task<PlcReadResult> TryReadAsync(string address, string targetType = null, int? stringLength = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                await WriteLogAsync("读取失败：PLC 点位地址为空", ct).ConfigureAwait(false);
                return PlcReadResult.Fail("PLC 点位地址不能为空");
            }

            // 读取委托快照，避免在异步操作中被外部修改
            PlcReadDelegate readFunc;
            PlcReadStringDelegate readStringFunc;
            // 获取委托快照
            GetSnapshot(out readFunc, out readStringFunc);

            string cleanAddr = address.Trim();
            bool useStringDelegate = string.Equals(targetType, "string", StringComparison.OrdinalIgnoreCase);// 仅当目标类型为 string 时才使用字符串读取委托不区分大小写
            try
            {
                object raw;
                if (useStringDelegate)
                {
                    if (readStringFunc == null && stringLength < 1)//判断是否传入了字符串读取委托和有效的长度
                    {
                        string err = string.Format(
                            "未传入 PLC 字符串读取委托，无法按长度 [{0}] 读取点位 [{1}]",
                            stringLength.Value,
                            cleanAddr);
                        await WriteLogAsync(err, ct).ConfigureAwait(false);
                        return PlcReadResult.Fail(err);
                    }
                    string strVal = await readStringFunc(cleanAddr, stringLength.Value, ct).ConfigureAwait(false);
                    raw = strVal == null ? null : strVal.TrimEnd('\0', ' '); // 仅清理 PLC 定长字符串尾部的空字符与填充空格，保留前导内容
                }
                else
                {
                    if (readFunc == null)
                    {
                        string err = string.Format("未传入 PLC 读取委托，无法读取点位 [{0}]", cleanAddr);
                        await WriteLogAsync(err, ct).ConfigureAwait(false);
                        return PlcReadResult.Fail(err);
                    }

                    raw = await readFunc(cleanAddr, targetType, ct).ConfigureAwait(false);
                }

                if (raw == null || string.IsNullOrWhiteSpace(targetType))
                {
                    await WriteLogAsync(
                        string.Format("读取点位 [{0}] 成功，原始值: {1}", cleanAddr, raw ?? "null"),
                        ct).ConfigureAwait(false);
                    return PlcReadResult.Ok(raw);
                }

                object converted = ConvertByTypeName(raw, targetType);
                await WriteLogAsync(
                    string.Format("读取点位 [{0}] 成功，类型 [{1}]，值: {2}", cleanAddr, targetType, converted ?? "null"),
                    ct).ConfigureAwait(false);
                return PlcReadResult.Ok(converted);
            }
            catch (OperationCanceledException)
            {
                string err = string.Format("读取 PLC 点位 [{0}] 超时或已取消", cleanAddr);
                await WriteLogAsync(err, ct).ConfigureAwait(false);
                return PlcReadResult.Fail(err);
            }
            catch (Exception ex)
            {
                string err = string.Format("读取或转换 PLC 点位 [{0}] 失败: {1}", cleanAddr, ex.Message);
                await WriteLogAsync(err, ct).ConfigureAwait(false);
                return PlcReadResult.Fail(err);
            }
        }
        #region 类型转换
        private static object ConvertByTypeName(object raw, string targetType)
        {
            string key = targetType.Trim().ToLowerInvariant();
            switch (key)
            {
                case "int":
                case "int32":
                    return Convert.ToInt32(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                case "uint":
                case "uint32":
                    return Convert.ToUInt32(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                case "long":
                case "int64":
                    return Convert.ToInt64(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                case "short":
                case "int16":
                    return Convert.ToInt16(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                case "ushort":
                case "uint16":
                    return Convert.ToUInt16(Convert.ToDouble(raw, CultureInfo.InvariantCulture));
                case "float":
                case "single":
                    return Convert.ToSingle(raw, CultureInfo.InvariantCulture);
                case "double":
                    return Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                case "decimal":
                    return Convert.ToDecimal(raw, CultureInfo.InvariantCulture);
                case "bool":
                case "boolean":
                    return ConvertToBool(raw);
                case "string":
                    return Convert.ToString(raw, CultureInfo.InvariantCulture);
                default:
                    return raw;
            }
        }

        private static bool ConvertToBool(object raw)
        {
            if (raw is bool)
                return (bool)raw;

            string s = raw as string;
            if (s != null)
            {
                string trimmed = s.Trim();
                return trimmed.Equals("true", StringComparison.OrdinalIgnoreCase) || trimmed == "1";
            }

            return Convert.ToDouble(raw, CultureInfo.InvariantCulture) != 0;
        }
        #endregion
    }
}