using DataClass;
using MesManger;
using Newtonsoft.Json;
using Sunny.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MesManger
{
    /// <summary>作为调用核心</summary>
    public static class Core
    {
        /// <summary>
        /// 注入委托，创建实例。读取PLC数据
        /// </summary>
        /// <param name="readFunc">常规点位读取委托。</param>
        /// <param name="readStringFunc">定长字符串读取委托。</param>
        public static PlcAccessService plcSever;
        /// <summary> URL和Json规则管理 URL使用这个读取 </summary>
        public static List<RulerUrl> RulerUrls;
        /// <summary>心跳规则</summary>
        public static RulerHeartbeat _HearURL;
        #region 外部调用
        /// <summary>获取指定索引的规则生成的 JSON 数据</summary>
        public async static Task<string> GetJsonData(int index)
        {
            if(index < 0 || index >= Core.RulerUrls.Count)
                return "索引越界";
            return await GeneratePayloadJsonAsync(Core.RulerUrls[index]);
        }
        /// <summary>获取指定规则生成的 JSON 数据</summary>
        public static async Task<string> GetJsonData(RulerUrl item)
        {
            return await GeneratePayloadJsonAsync(item);
        }
        public static async Task<string> GetJsonData(RulerHeartbeat item) 
        {
            return await GeneratePayloadJsonAsync(item);
        }
        #endregion
        /// <summary>存储规则和 url</summary>
        public static string _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "mes_manager_config.json");

        /// <summary>PLC 备注</summary>
        public static string _configPLCFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "mes_manager_plc_config.json");

        /// <summary>属性备注</summary>
        public static string _configPropertyFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "mes_manager_property_config.json");
        /// <summary>心跳地址</summary>
        public static string _configHeartbeatFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "mes_manager_heartbeat_config.json");
       

        #region 规则配置文件的加载和保存

                /// <summary>加载配置文件。</summary>
        public static void Load()
        {
            if (!File.Exists(_configFilePath))
            {
                RulerUrls = new List<RulerUrl>();
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(_configFilePath, Encoding.UTF8);
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        RulerUrls = new List<RulerUrl>();
                    }

                    RulerUrls = JsonConvert.DeserializeObject<List<RulerUrl>>(json)
                               ?? new List<RulerUrl>();
                }
                catch
                {
                    // 文件损坏时降级为空列表，不让程序起不来
                    RulerUrls = new List<RulerUrl>();
                }
            }
            // 加载心跳地址
            if (File.Exists(_configHeartbeatFilePath))
            {
                string json = File.ReadAllText(_configHeartbeatFilePath, Encoding.UTF8);
                _HearURL = JsonConvert.DeserializeObject<RulerHeartbeat>(json) ?? new RulerHeartbeat();
            }
            else
            {
                _HearURL=new RulerHeartbeat();
            }
        }

        /// <summary>保存配置文件。</summary>
        public static void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(_configFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonConvert.SerializeObject(
                    RulerUrls ?? new List<RulerUrl>(),
                    Formatting.Indented);

                File.WriteAllText(_configFilePath, json, new UTF8Encoding(false));

                // 保存心跳地址
                dir = Path.GetDirectoryName(_configHeartbeatFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                json = JsonConvert.SerializeObject(
                    _HearURL ?? new RulerHeartbeat(),
                    Formatting.Indented);
                File.WriteAllText(_configHeartbeatFilePath, json, new UTF8Encoding(false));
            }
            catch(Exception ex)
            {
              UIMessageBox.ShowError("保存配置文件失败：" + ex.Message);
            }
        }

        #endregion

        #region 填入数据

        // ---------- PLC 表达式解析 ----------
        private static readonly Regex PlcCallRegex =
            new Regex(@"^\s*PLC\(\s*(?<addr>[^"",\s]+)\s*,\s*(?<len>\d+)\s*,\s*(?<type>[^"",\s\)]+)\s*\)\s*$",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // ---------- 属性路径 / 目标路径解析：carriercode / classdata[0].name / classdata[*].name ----------
        private static readonly Regex SegmentRegex =
            new Regex(@"^(?<name>[^\[]+)(\[(?<index>\*|\d+)\])?$", RegexOptions.Compiled);

        /// <summary>
        /// 按一组规则生成上传报文。
        /// 取值优先级：@ 显式常量 → MseUPdata 静态属性 → PLC 表达式 → 常量（SourceValue 原样）。
        /// TargetField 支持嵌套路径：a.b.c / classdata[0].name / classdata[1].value。
        /// 必填字段取到空值时抛异常，避免生成残缺报文。
        /// </summary>
        public static async Task<Dictionary<string, object>> BuildPayloadAsync(
            IEnumerable<UploadRule> rules, CancellationToken ct = default)
        {
            var payload = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (rules == null) return payload;

            foreach (UploadRule rule in rules)
            {
                ct.ThrowIfCancellationRequested();
                if (rule == null || !rule.Enabled) continue;

                string targetField = (rule.TargetField ?? string.Empty).Trim();
                if (targetField.Length == 0) continue;

                object value = await ResolveValueAsync(rule, ct).ConfigureAwait(false);
                value = ConvertByTargetType(value, rule.TargetType, rule.Format, rule.StringLength);

                // 取值为空时用 DefaultValue 兜底
                if (IsEmptyValue(value) && !string.IsNullOrEmpty(rule.DefaultValue))
                    value = ConvertByTargetType(rule.DefaultValue, rule.TargetType, rule.Format, rule.StringLength);

                if (IsEmptyValue(value) && rule.IsRequired)
                    throw new InvalidOperationException("必填字段 [" + targetField + "] 值为空");

                // 按路径写入：TargetField 为 classdata[0].name 时自动生成嵌套结构
                AssignByPath(payload, targetField, value);
            }
            return payload;
        }

        /// <summary>把报文字典序列化为 JSON 字符串。</summary>
        public static string SerializePayload(IDictionary<string, object> payload)
        {
            if (payload == null) return "{}";
            return JsonConvert.SerializeObject(payload, Formatting.Indented);
        }

        // ---------- 嵌套赋值 ----------

        /// <summary>
        /// 按路径把值写入嵌套 Dictionary：
        ///   "classdata[0].name" → { "classdata": [ { "name": value } ] }
        ///   "header.station"    → { "header": { "station": value } }
        ///   "a.b.c"             → { "a": { "b": { "c": value } } }
        /// 下标不足时自动补齐 null；[*] 在赋值时按平铺 key 处理。
        /// </summary>
        private static void AssignByPath(
            Dictionary<string, object> root, string path, object value)
        {
            if (root == null || string.IsNullOrWhiteSpace(path)) return;

            string[] segments = path.Split('.');
            object current = root;

            for (int i = 0; i < segments.Length; i++)
            {
                Match m = SegmentRegex.Match(segments[i].Trim());
                if (!m.Success) return;

                string name = m.Groups["name"].Value;
                string idx = m.Groups["index"].Value;
                bool last = i == segments.Length - 1;

                Dictionary<string, object> dict = current as Dictionary<string, object>;
                if (dict == null) return;

                if (string.IsNullOrEmpty(idx))
                {
                    if (last) { dict[name] = value; return; }

                    object next;
                    if (!dict.TryGetValue(name, out next) || !(next is Dictionary<string, object>))
                    {
                        next = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                        dict[name] = next;
                    }
                    current = next;
                }
                else
                {
                    if (idx == "*")
                    {
                        // 通配在赋值时没有明确语义，按平铺 key 处理
                        dict[name] = value;
                        return;
                    }

                    int n;
                    if (!int.TryParse(idx, NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                        return;

                    List<object> list;
                    if (!dict.TryGetValue(name, out var existing) || !(existing is List<object>))
                    {
                        list = new List<object>();
                        dict[name] = list;
                    }
                    else list = (List<object>)existing;

                    while (list.Count <= n) list.Add(null);   // 下标不足时补齐

                    if (last) { list[n] = value; return; }

                    if (!(list[n] is Dictionary<string, object>))
                        list[n] = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    current = list[n];
                }
            }
        }

        // ---------- 取值 ----------

        private static async Task<object> ResolveValueAsync(UploadRule rule, CancellationToken ct)
        {
            string sourceValue = (rule.SourceValue ?? string.Empty).Trim();
            if (sourceValue.Length == 0) return null;

            // 1. 常量：@ 前缀是显式常量标记，去除后返回；其余原样
            if (sourceValue.StartsWith("@"))
                return sourceValue.Substring(1);
            // 2. 属性路径：从 MseUPdata 静态类取值
            object propValue;
            if (TryResolvePropertyPath(null, sourceValue, out propValue))
                return propValue;
            // 3. PLC 表达式
            string addr, plcType, plcErr;
            int len;
            bool looksLikePlc = TryParsePlcExpression(sourceValue, out addr, out len, out plcType, out plcErr);
            if (rule.SourceType == RuleSourceType.PlcTag || looksLikePlc)
            {
                if (!looksLikePlc)
                    throw new InvalidOperationException(
                        "规则 [" + (rule.TargetField ?? "") + "] PLC 表达式无效：" + plcErr);
                if (plcSever == null) return "没有 PLC 方法传入";
                PlcReadResult r = await plcSever
                    .TryReadAsync(addr, plcType, len, ct)
                    .ConfigureAwait(false);

                if (!r.Success)
                    throw new InvalidOperationException(
                        "读取 PLC [" + addr + "] 失败：" + r.Error);

                return r.Value;
            }

            // 像路径但解析失败（如 classdata 未赋值）：返回 null，交给 DefaultValue / IsRequired
            if (sourceValue.Contains(".") || sourceValue.Contains("["))
                return null;

            return sourceValue;
        }

        // ---------- PLC 表达式解析 ----------

        public static bool TryParsePlcExpression( string expression, out string address, out int length, out string plcType, out string error)
        {
            address = null;
            length = 0;
            plcType = null;
            error = null;

            string s = (expression ?? string.Empty).Trim();
            if (s.Length == 0) { error = "PLC 表达式为空"; return false; }

            Match m = PlcCallRegex.Match(s);
            if (!m.Success)
            {
                error = "格式应为 PLC(地址, 长度, 类型)，参数不加引号，例如 PLC(D200, 1, int)";
                return false;
            }

            address = m.Groups["addr"].Value.Trim();
            if (address.Length == 0) { error = "PLC 地址为空"; return false; }

            if (!int.TryParse(m.Groups["len"].Value, NumberStyles.Integer,
                              CultureInfo.InvariantCulture, out length) || length <= 0)
            {
                error = "PLC 长度必须是大于 0 的整数";
                return false;
            }

            plcType = m.Groups["type"].Value.Trim();
            return true;
        }

        // ---------- 属性路径解析 ----------

        /// <summary>
        /// 逐段解析属性路径。data 为 null 时表示从 MseUPdata 静态类开始。
        /// </summary>
        private static bool TryResolvePropertyPath(object data, string path, out object value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(path)) return false;

            string[] segments = path.Split('.');
            object current = data;   // 顶层 data 可以是 null，表示从静态类开始

            for (int i = 0; i < segments.Length; i++)
            {
                Match m = SegmentRegex.Match(segments[i].Trim());
                if (!m.Success) return false;

                string name = m.Groups["name"].Value;
                string idx = m.Groups["index"].Value;

                if (idx == "*")
                {
                    object next = GetMemberValue(current, name);
                    List<object> items = EnumerateAsObjects(next);
                    if (items == null) return false;

                    string remaining = i + 1 < segments.Length
                        ? string.Join(".", segments, i + 1, segments.Length - i - 1)
                        : null;

                    var vals = new List<string>();
                    foreach (object item in items)
                    {
                        if (item == null) { vals.Add(string.Empty); continue; }

                        if (remaining == null)
                        {
                            vals.Add(Convert.ToString(item, CultureInfo.InvariantCulture) ?? string.Empty);
                        }
                        else
                        {
                            object sub;
                            vals.Add(TryResolvePropertyPath(item, remaining, out sub)
                                ? (Convert.ToString(sub, CultureInfo.InvariantCulture) ?? string.Empty)
                                : string.Empty);
                        }
                    }
                    value = string.Join(",", vals);
                    return true;
                }

                object nextVal = GetMemberValue(current, name);

                if (i == segments.Length - 1)
                {
                    // 属性不存在时视为路径未命中，让调用方走常量或 null
                    if (nextVal == null && !MemberExists(current, name)) return false;
                    value = nextVal;
                    return true;
                }
                if (nextVal == null) return false;

                if (!string.IsNullOrEmpty(idx))
                {
                    int n;
                    if (!int.TryParse(idx, NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                        return false;
                    IList list = nextVal as IList;
                    if (list == null || n < 0 || n >= list.Count) return false;
                    current = list[n];
                }
                else
                {
                    current = nextVal;
                }
            }

            value = current;
            return true;
        }

        /// <summary>
        /// 取成员值：obj 为 null 时从 MseUPdata 静态类读；否则走实例反射。
        /// </summary>
        private static object GetMemberValue(object obj, string name)
        {
            if (obj == null)
            {
                Type st = typeof(MseUPdata);
                PropertyInfo sp = st.GetProperty(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
                if (sp != null) return sp.GetValue(null);

                FieldInfo sf = st.GetField(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
                if (sf != null) return sf.GetValue(null);
                return null;
            }

            Type t = obj.GetType();
            PropertyInfo p = t.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p != null) return p.GetValue(obj);

            FieldInfo f = t.GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (f != null) return f.GetValue(obj);
            return null;
        }

        /// <summary>
        /// 成员是否存在（不读值）：obj 为 null 时查 MseUPdata 静态成员。
        /// 用于区分“属性存在但值为 null”和“属性根本不存在”。
        /// </summary>
        private static bool MemberExists(object obj, string name)
        {
            if (obj == null)
            {
                Type st = typeof(MseUPdata);
                return st.GetProperty(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase) != null
                    || st.GetField(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase) != null;
            }

            Type t = obj.GetType();
            return t.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase) != null
                || t.GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase) != null;
        }

        private static List<object> EnumerateAsObjects(object obj)
        {
            if (obj == null || obj is string) return null;
            IEnumerable e = obj as IEnumerable;
            if (e == null) return null;

            var list = new List<object>();
            foreach (object item in e) list.Add(item);
            return list;
        }

        // ---------- 类型转换 ----------

        private static object ConvertByTargetType(
            object value, string targetType, string format, int? stringLength)
        {
            if (value == null) return null;

            string type = (targetType ?? "string").Trim().ToLowerInvariant();
            object result;

            switch (type)
            {
                case "int":
                case "int32": result = Convert.ToInt32(value, CultureInfo.InvariantCulture); break;
                case "uint":
                case "uint32": result = Convert.ToUInt32(value, CultureInfo.InvariantCulture); break;
                case "long":
                case "int64": result = Convert.ToInt64(value, CultureInfo.InvariantCulture); break;
                case "short":
                case "int16": result = Convert.ToInt16(value, CultureInfo.InvariantCulture); break;
                case "ushort":
                case "uint16": result = Convert.ToUInt16(value, CultureInfo.InvariantCulture); break;
                case "float":
                case "single": result = Convert.ToSingle(value, CultureInfo.InvariantCulture); break;
                case "double": result = Convert.ToDouble(value, CultureInfo.InvariantCulture); break;
                case "decimal": result = Convert.ToDecimal(value, CultureInfo.InvariantCulture); break;
                case "bool":
                case "boolean": result = ConvertToBool(value); break;
                case "datetime":
                case "date":
                    {
                        string s = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                        result = string.IsNullOrEmpty(format)
                            ? Convert.ToDateTime(value, CultureInfo.InvariantCulture)
                            : DateTime.ParseExact(s, format, CultureInfo.InvariantCulture);
                        break;
                    }
                default:
                    result = Convert.ToString(value, CultureInfo.InvariantCulture);
                    if (!string.IsNullOrEmpty(format) && value is IFormattable &&
                        (value is int || value is long || value is double || value is float || value is decimal))
                    {
                        result = ((IFormattable)value).ToString(format, CultureInfo.InvariantCulture);
                    }
                    break;
            }

            if (result is string && stringLength.HasValue && stringLength.Value > 0)
            {
                string str = (string)result;
                if (str.Length > stringLength.Value) result = str.Substring(0, stringLength.Value);
            }
            return result;
        }

        private static bool ConvertToBool(object raw)
        {
            if (raw is bool) return (bool)raw;
            string s = raw as string;
            if (s != null)
            {
                string t = s.Trim();
                return t.Equals("true", StringComparison.OrdinalIgnoreCase) || t == "1";
            }
            return Convert.ToDouble(raw, CultureInfo.InvariantCulture) != 0;
        }

        private static bool IsEmptyValue(object value)
        {
            if (value == null) return true;
            string s = value as string;
            return s != null && s.Trim().Length == 0;
        }

        // ---------- 规则解析 ----------

        // ★ 把原来的 private 改成 public，并补充报文格式
        public static bool TryParseRules(string json, out List<UploadRule> rules, out string error)
        {
            rules = null;
            error = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                rules = new List<UploadRule>();
                return true;
            }

            List<string> warnings;
            if (RuleJsonConverter.TryParseRulesJson(json, out rules, out warnings, out error))
                return true;

            List<UploadRule> templateRules;
            string templateError;
            if (RuleJsonConverter.TryParseTemplateJson(json, out templateRules, out templateError))
            {
                rules = templateRules;
                error = string.Empty;
                return true;
            }

            List<UploadRule> finalRules;
            string finalError;
            if (RuleJsonConverter.TryParseFinalTemplateJson(json, out finalRules, out finalError))
            {
                rules = finalRules;
                error = string.Empty;
                return true;
            }

            error = "无法解析。简写错误：" + templateError + "；报文错误：" + finalError;
            return false;
        }
        // ★ 新增一个专门用于生成报文预览 JSON 的方法
        public static async Task<string> GeneratePayloadJsonAsync(RulerUrl item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Rulee))
                return "（未配置规则）";

            List<UploadRule> rules;
            string error;
            if (!TryParseRules(item.Rulee, out rules, out error))
                return "规则解析失败: " + error;

            try
            {
                Dictionary<string, object> payload = await BuildPayloadAsync(rules);
                return SerializePayload(payload);
            }
            catch (Exception ex)
            {
                return "生成失败: " + ex.Message;
            }
        }
        #endregion
    }

    /// <summary>URL 和规则</summary>
    public class RulerUrl
    {
        /// <summary>存储地址</summary>
        public string Url;

        /// <summary>存储规则</summary>
        public string Rulee;
    }
    /// <summary>URL 和规则</summary>
    public class RulerHeartbeat: RulerUrl
    {
        public int Time;
        public int Timeout;
    }
}

