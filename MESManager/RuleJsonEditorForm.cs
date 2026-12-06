using DataClass;
using MesManger;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MesManger
{
    public partial class RuleJsonEditorForm : UIForm
    {
        private int index;
        private bool isHeartbeatMode = false;
        public RuleJsonEditorForm(int index)
        {
            InitializeComponent();
            this.index = index;

            EditedRules = new List<UploadRule>();

            // index 越界防御：窗体照常打开，但规则区为空
            if (Core.RulerUrls == null || index < 0 || index >= Core.RulerUrls.Count)
            {
                txtJson.Text = string.Empty;
                Text = "编辑上传规则（索引无效）";
            }
            else
            {
                string raw = Core.RulerUrls[index].Rulee ?? string.Empty;
                Text = "编辑上传规则 - " + (Core.RulerUrls[index].Url ?? string.Empty);

                List<UploadRule> parsed;
                List<string> warnings;
                string error;

                // 先尝试解析确认数据合法，但直接显示原文本（所见即所得）
                if (TryParseRulesFromJson(raw, out parsed, out warnings, out error))
                {
                    EditedRules = parsed;
                    txtJson.Text = raw;
                }
                else
                {
                    txtJson.Text = raw;
                }
            }

            // PLC 表：文件字典的“键”是表达式、“值”是备注；文件不存在则为空表
            Dictionary<string, string> plcRemarks = LoadJsonDict(Core._configPLCFilePath);
            FillHintRows(dgvPlcHints, plcRemarks.Keys, plcRemarks);

            // 属性表：反射路径在前，备注文件里额外保留的路径在后
            Dictionary<string, string> propRemarks = LoadJsonDict(Core._configPropertyFilePath);
            FillHintRows(dgvPropHints,
                MergeExpressions(GetReflectedPropertyExpressions(), propRemarks.Keys),
                propRemarks);
        }
        /// <summary>
        /// 心跳使用
        /// </summary>
        /// <param name="heartbeat"></param>
        public RuleJsonEditorForm(RulerHeartbeat heartbeat)
        {
            InitializeComponent();
            isHeartbeatMode = true;
            EditedRules = new List<UploadRule>();

            string raw = heartbeat.Rulee ?? string.Empty;
            Text = "编辑上传规则 - " + (heartbeat.Url ?? string.Empty);

            List<UploadRule> parsed;
            List<string> warnings;
            string error;

            // 先尝试解析确认数据合法，但直接显示原文本（所见即所得）
            if (TryParseRulesFromJson(raw, out parsed, out warnings, out error))
            {
                EditedRules = parsed;
                txtJson.Text = raw;
            }
            else
            {
                txtJson.Text = raw;
            }

            // PLC 表：文件字典的“键”是表达式、“值”是备注；文件不存在则为空表
            Dictionary<string, string> plcRemarks = LoadJsonDict(Core._configPLCFilePath);
            FillHintRows(dgvPlcHints, plcRemarks.Keys, plcRemarks);

            // 属性表：反射路径在前，备注文件里额外保留的路径在后
            Dictionary<string, string> propRemarks = LoadJsonDict(Core._configPropertyFilePath);
            FillHintRows(dgvPropHints,
                MergeExpressions(GetReflectedPropertyExpressions(), propRemarks.Keys),
                propRemarks);
        }
        private void RuleJsonEditorForm_Shown(object sender, EventArgs e)
        {
            if (mainSplit != null && mainSplit.Width > 740)
            {
                int desired = (int)(mainSplit.Width * 0.60);
                int minDistance = mainSplit.Panel1MinSize;
                int maxDistance = mainSplit.Width - mainSplit.Panel2MinSize;
                if (maxDistance >= minDistance)
                {
                    if (desired < minDistance) desired = minDistance;
                    if (desired > maxDistance) desired = maxDistance;
                    mainSplit.SplitterDistance = desired;
                }
            }
        }

        public List<UploadRule> EditedRules { get; private set; }
        public List<UploadRule> ResultRules { get { return EditedRules; } }

        /// <summary>
        /// 保存规则：JSON 文本 → List&lt;UploadRule&gt; 校验合法后，原样保存用户输入的文本。
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (txtJson == null) return;

            if (Core.RulerUrls == null || index < 0 || index >= Core.RulerUrls.Count)
            {
                UIMessageBox.ShowWarning("规则索引无效，无法保存。");
                return;
            }

            List<UploadRule> parsed;
            List<string> warnings;
            string error;

            // 先转成类进行合法性校验：支持标准格式、简写格式、报文格式
            if (!TryParseRulesFromJson(txtJson.Text, out parsed, out warnings, out error))
            {
                UIMessageBox.ShowWarning("保存失败：" + error);
                return;
            }

            // 有被忽略/告警的规则时提示一次，用户确认后继续
            if (warnings != null && warnings.Count > 0)
            {
                string msg = string.Join("\r\n", warnings);
                if (MessageBox.Show(
                        msg + "\r\n\r\n是否仍要保存？",
                        "规则提示",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Warning) != DialogResult.OK)
                {
                    return;
                }
            }

            EditedRules = parsed;

            if (isHeartbeatMode)
            {
                Core._HearURL.Rulee = txtJson.Text;
            }
            else
            {
                // 保存文本原样
                Core.RulerUrls[index].Rulee = txtJson.Text;
            }    

            Core.Save();

            UIMessageBox.ShowSuccess("规则已保存。");
        }

        /// <summary>
        /// 保存表格：两张速查表的备注分别写入 PLC / 属性两个配置文件。
        /// </summary>
        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, string> plcRemarks = CollectRemarksFrom(dgvPlcHints);
                Dictionary<string, string> propRemarks = CollectRemarksFrom(dgvPropHints);

                WriteJsonFile(Core._configPLCFilePath, plcRemarks);
                WriteJsonFile(Core._configPropertyFilePath, propRemarks);

                UIMessageBox.ShowSuccess(
                    "备注已保存（PLC：" + plcRemarks.Count + " 条，属性：" + propRemarks.Count + " 条）。");
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError("保存备注失败：" + ex.Message);
            }
        }

        /// <summary>规则编写说明窗体。</summary>
        private void BtnHelp_Click(object sender, EventArgs e)
        {
            using (RuleHelpForm help = new RuleHelpForm())
            {
                help.ShowDialog(this);
            }
        }

        /// <summary>
        /// 校验规则是否正确：JSON 结构、字段合法性、PLC 表达式、类型一致性。
        /// 只读 txtJson，不修改 Core、不落盘。
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtJson == null) return;

            List<UploadRule> parsed;
            List<string> warnings;
            string error;

            if (!TryParseRulesFromJson(txtJson.Text, out parsed, out warnings, out error))
            {
                UIMessageBox.ShowWarning("校验失败：" + error);
                return;
            }

            var errors = new List<string>();
            var tips = new List<string>();
            if (warnings != null) tips.AddRange(warnings);

            var knownPaths = new HashSet<string>(
                GetReflectedPropertyExpressions(), StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < parsed.Count; i++)
            {
                UploadRule r = parsed[i];
                if (r == null || !r.Enabled) continue;

                string tag = "第 " + (i + 1) + " 条 [" + (r.TargetField ?? "") + "]：";
                string sv = (r.SourceValue ?? string.Empty).Trim();
                bool looksLikePlc = sv.StartsWith("PLC(", StringComparison.OrdinalIgnoreCase);

                // ---------- PLC 校验 ----------
                if (r.SourceType == RuleSourceType.PlcTag || looksLikePlc)
                {
                    string addr, plcType, plcErr;
                    int len;

                    if (!Core.TryParsePlcExpression(sv, out addr, out len, out plcType, out plcErr))
                    {
                        errors.Add(tag + "PLC 表达式无效：" + plcErr);
                    }
                    else
                    {
                        // SourceType 与表达式不一致
                        if (r.SourceType != RuleSourceType.PlcTag)
                            tips.Add(tag + "SourceValue 是 PLC 表达式，但 SourceType 是 " + r.SourceType + "，建议改为 PlcTag");

                        // TargetType 与 PLC 类型一致性
                        string targetType = (r.TargetType ?? "string").Trim().ToLowerInvariant();
                        if (targetType.Length > 0 && !IsSameTypeFamily(plcType, targetType))
                        {
                            tips.Add(tag + "PLC 类型 " + plcType + " 与 TargetType " + targetType + " 不一致，运行时可能转换失败");
                        }
                    }
                }
                else if (r.SourceType == RuleSourceType.Property && sv.Length > 0)
                {
                    // 只对“看起来像路径”的值做命中检查，避免把 L01 这类常量误报
                    bool looksLikePath = sv.Contains(".") || sv.Contains("[");
                    if (looksLikePath && !knownPaths.Contains(sv))
                        tips.Add(tag + "SourceValue \"" + sv + "\" 未在 MseUPdata 中找到对应属性路径");
                }

                // ---------- TargetType 合法性（所有规则通用） ----------
                if (!IsValidTargetType(r.TargetType))
                    errors.Add(tag + "TargetType \"" + r.TargetType + "\" 不受支持");
            }

            // ---------- 汇总 ----------
            if (errors.Count == 0 && tips.Count == 0)
            {
                UIMessageBox.ShowSuccess("校验通过，共 " + parsed.Count + " 条有效规则。");
                return;
            }

            var sb = new StringBuilder();
            if (errors.Count > 0)
            {
                sb.AppendLine("发现 " + errors.Count + " 个错误：");
                foreach (string s in errors) sb.AppendLine("  " + s);
                sb.AppendLine();
            }
            if (tips.Count > 0)
            {
                sb.AppendLine("提示 " + tips.Count + " 条：");
                foreach (string s in tips) sb.AppendLine("  " + s);
            }

            if (errors.Count > 0)
                UIMessageBox.ShowError(sb.ToString());
            else
                UIMessageBox.ShowWarning(sb.ToString());
        }

        #region 规则转换
        /// <summary>
        /// JSON → List&lt;UploadRule&gt;：支持 标准格式、简写模板、最终报文结构 三种解析。
        /// </summary>
        private static bool TryParseRulesFromJson(string json, out List<UploadRule> rules, out List<string> warnings,out string error)
        {
            // 1. 尝试标准格式
            if (RuleJsonConverter.TryParseRulesJson(json, out rules, out warnings, out error))
                return true;

            // 2. 尝试简写格式 [{"a": "b"}]
            List<UploadRule> templateRules;
            string templateError;
            if (RuleJsonConverter.TryParseTemplateJson(json, out templateRules, out templateError))
            {
                rules = templateRules;
                warnings = new List<string>();
                error = string.Empty;
                return true;
            }

            // 3. 尝试最终报文结构 {"a": {"b": "c"}}
            List<UploadRule> finalRules;
            string finalError;
            if (RuleJsonConverter.TryParseFinalTemplateJson(json, out finalRules, out finalError))
            {
                rules = finalRules;
                warnings = new List<string>();
                error = string.Empty;
                return true;
            }

            // 若全部失败，返回简写格式的错误提示更友好
            error = "无法解析。简写错误：" + templateError + "；报文错误：" + finalError;
            return false;
        }

        #endregion

        #region 反射属性

        /// <summary>
        /// 反射 MseUPdata 的所有可读属性，生成规则表用的属性路径。
        /// 集合属性（如 List&lt;DataClass&gt; classdata）展开成 classdata[0].name 与 classdata[*].name。
        /// </summary>
        private static List<string> GetReflectedPropertyExpressions()
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            ReflectProperties(typeof(MseUPdata), string.Empty, result, seen);
            return result;
        }

        private static void ReflectProperties(Type type, string prefix, List<string> result, HashSet<string> seen)
        {
            if (type == null || type == typeof(string)) return;

            // 静态类 MseUPdata 编译后是 abstract + sealed，属性用 Static 反射；普通类 DataClass 用 Instance
            BindingFlags flags = (type.IsAbstract && type.IsSealed)
                ? BindingFlags.Public | BindingFlags.Static
                : BindingFlags.Public | BindingFlags.Instance;

            foreach (PropertyInfo p in type.GetProperties(flags))
            {
                if (p.GetIndexParameters().Length > 0 || !p.CanRead) continue;

                string path = string.IsNullOrEmpty(prefix) ? p.Name : prefix + "." + p.Name;
                Type pt = p.PropertyType;

                Type elementType = GetEnumerableElementType(pt);
                if (elementType != null)
                {
                    // 集合属性：分别给出 [0] 与 [*] 两种取值形式
                    var subPaths = new List<string>();
                    ReflectProperties(elementType, string.Empty, subPaths,
                                      new HashSet<string>(StringComparer.OrdinalIgnoreCase));

                    if (subPaths.Count == 0)
                    {
                        AddIfNew(result, seen, path + "[0]");
                        AddIfNew(result, seen, path + "[*]");
                    }
                    else
                    {
                        foreach (string sp in subPaths)
                        {
                            AddIfNew(result, seen, path + "[0]." + sp);
                            AddIfNew(result, seen, path + "[*]." + sp);
                        }
                    }
                }
                else if (IsSimpleType(pt))
                {
                    AddIfNew(result, seen, path);
                }
                else
                {
                    // 嵌套复杂类型继续深入
                    ReflectProperties(pt, path, result, seen);
                }
            }
        }

        private static void AddIfNew(List<string> list, HashSet<string> seen, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (seen.Add(path)) list.Add(path);
        }

        private static bool IsSimpleType(Type t)
        {
            if (t == null) return false;
            return t.IsPrimitive || t.IsEnum || t == typeof(string)
                || t == typeof(decimal) || t == typeof(DateTime)
                || t == typeof(DateTimeOffset) || t == typeof(TimeSpan) || t == typeof(Guid);
        }

        private static Type GetEnumerableElementType(Type t)
        {
            if (t == null || t == typeof(string)) return null;
            if (t.IsArray) return t.GetElementType();

            if (t.IsGenericType)
            {
                Type def = t.GetGenericTypeDefinition();
                if (def == typeof(List<>) || def == typeof(IList<>) ||
                    def == typeof(IEnumerable<>) || def == typeof(ICollection<>))
                    return t.GetGenericArguments()[0];
            }

            foreach (Type i in t.GetInterfaces())
                if (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                    return i.GetGenericArguments()[0];

            return null;
        }

        /// <summary>
        /// 反射结果在前、备注文件里额外键在后，按忽略大小写去重。
        /// </summary>
        private static List<string> MergeExpressions(
            IEnumerable<string> reflected, IEnumerable<string> extraFromFile)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (reflected != null)
            {
                foreach (string s in reflected)
                {
                    if (string.IsNullOrWhiteSpace(s)) continue;
                    if (seen.Add(s.Trim())) result.Add(s.Trim());
                }
            }

            if (extraFromFile != null)
            {
                foreach (string s in extraFromFile)
                {
                    if (string.IsNullOrWhiteSpace(s)) continue;
                    if (seen.Add(s.Trim())) result.Add(s.Trim());
                }
            }

            return result;
        }

        #endregion

        #region 备注读写

        private static void WriteJsonFile(string path, Dictionary<string, string> dict)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string json = JsonConvert.SerializeObject(
                dict ?? new Dictionary<string, string>(),
                Formatting.Indented);

            File.WriteAllText(path, json, new UTF8Encoding(false));
        }

        private static Dictionary<string, string> LoadJsonDict(string path)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(path)) return dict;

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json)) return dict;

                Dictionary<string, string> parsed =
                    JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                if (parsed != null)
                {
                    foreach (KeyValuePair<string, string> kv in parsed)
                    {
                        if (string.IsNullOrWhiteSpace(kv.Key)) continue;
                        dict[kv.Key.Trim()] = kv.Value ?? string.Empty;
                    }
                }
            }
            catch
            {
                // 文件损坏时安全降级为空字典，不影响编辑器打开
            }
            return dict;
        }

        private static Dictionary<string, string> CollectRemarksFrom(DataGridView grid)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (grid == null) return dict;

            grid.EndEdit();   // 提交单元格当前编辑值，否则最后一行改动会丢

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                string expr = Convert.ToString(row.Cells[0].Value) ?? string.Empty;
                string remark = Convert.ToString(row.Cells[1].Value) ?? string.Empty;

                if (string.IsNullOrWhiteSpace(expr)) continue;
                dict[expr.Trim()] = remark;
            }
            return dict;
        }

        /// <summary>
        /// 把表达式列表填入速查表：第 0 列是表达式，第 1 列是备注；
        /// 若 remarks 中已有该表达式的备注，则回填到第 1 列。
        /// </summary>
        private static void FillHintRows(
            DataGridView grid,
            IEnumerable<string> expressions,
            Dictionary<string, string> remarks)
        {
            if (grid == null) return;

            grid.Rows.Clear();
            if (expressions == null) return;

            if (remarks == null)
                remarks = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string expr in expressions)
            {
                if (string.IsNullOrWhiteSpace(expr)) continue;

                string remark;
                if (!remarks.TryGetValue(expr, out remark))
                    remark = string.Empty;

                grid.Rows.Add(expr, remark ?? string.Empty);
            }
        }

        #endregion

        #region 数据校验

        private static bool IsValidTargetType(string t)
        {
            if (string.IsNullOrWhiteSpace(t)) return false;
            switch (t.Trim().ToLowerInvariant())
            {
                case "string":
                case "int":
                case "int32":
                case "long":
                case "int64":
                case "short":
                case "int16":
                case "uint":
                case "uint32":
                case "ushort":
                case "uint16":
                case "float":
                case "single":
                case "double":
                case "decimal":
                case "bool":
                case "boolean":
                case "datetime":
                case "date":
                    return true;
                default:
                    return false;
            }
        }
        /// <summary>
        /// 判断 PLC 类型与 TargetType 是否属于同一族（如 int/int32 视为一致）。
        /// 不同族（如 int 与 string）返回 false。
        /// </summary>
        private static bool IsSameTypeFamily(string plcType, string targetType)
        {
            string a = NormalizeType(plcType);
            string b = NormalizeType(targetType);
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizeType(string t)
        {
            switch ((t ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "int32": return "int";
                case "uint32": return "uint";
                case "int64": return "long";
                case "int16": return "short";
                case "uint16": return "ushort";
                case "single": return "float";
                case "boolean": return "bool";
                case "date": return "datetime";
                default: return (t ?? string.Empty).Trim().ToLowerInvariant();
            }
        }

        #endregion
    }
}

namespace MesManger
{
    /// <summary>
    /// 规则 JSON 与 List&lt;UploadRule&gt; 的互转。只做转换，不读写文件。
    /// </summary>
    public static class RuleJsonConverter
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Include,   // StringLength/Format 为 null 时也写出
            MissingMemberHandling = MissingMemberHandling.Ignore,
            ObjectCreationHandling = ObjectCreationHandling.Replace
        };

        /// <summary>规则列表 → 标准规则 JSON 字符串。</summary>
        public static string SerializeRulesToJson(IList<UploadRule> rules)
        {
            if (rules == null) rules = new List<UploadRule>();
            return JsonConvert.SerializeObject(rules, Settings);
        }

        /// <summary>
        /// 标准规则格式：[ { "TargetField": ..., "SourceType": "Property", ... } ]
        /// </summary>
        public static bool TryParseRulesJson(
            string json, out List<UploadRule> rules, out List<string> warnings, out string error)
        {
            rules = null;
            warnings = new List<string>();
            error = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                rules = new List<UploadRule>();
                return true;
            }

            try
            {
                JToken root = JToken.Parse(json);
                if (root.Type != JTokenType.Array)
                {
                    error = "规则必须是 JSON 数组";
                    return false;
                }

                // 修复点：先检查是否包含任何标准字段（如 TargetField）
                // 如果完全没有，说明这是简写模板或报文模板格式，直接返回 false 让外层去尝试
                JArray arr = (JArray)root;
                if (arr.Count > 0)
                {
                    bool anyStandardField = false;
                    foreach (JToken item in arr)
                    {
                        if (item.Type != JTokenType.Object) continue;
                        foreach (JProperty prop in ((JObject)item).Properties())
                        {
                            if (IsKnownUploadRuleField(prop.Name))
                            {
                                anyStandardField = true;
                                break;
                            }
                        }
                        if (anyStandardField) break;
                    }

                    if (!anyStandardField)
                    {
                        error = "这不是标准规则格式（缺少 TargetField 等标准字段）";
                        return false;
                    }
                }

                List<UploadRule> parsed = root.ToObject<List<UploadRule>>(JsonSerializer.Create(Settings))
                                          ?? new List<UploadRule>();

                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < parsed.Count; i++)
                {
                    UploadRule r = parsed[i];
                    if (r == null)
                    {
                        error = "第 " + (i + 1) + " 条规则为空";
                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(r.TargetField))
                    {
                        if (r.IsRequired)
                        {
                            error = "第 " + (i + 1) + " 条规则缺少 TargetField";
                            return false;
                        }
                        warnings.Add("第 " + (i + 1) + " 条规则未填 TargetField，已忽略");
                        continue;
                    }

                    if (r.Enabled && !seen.Add(r.TargetField.Trim()))
                    {
                        error = "TargetField 重复：" + r.TargetField;
                        return false;
                    }
                }

                rules = parsed;
                return true;
            }
            catch (Exception ex)
            {
                error = "JSON 格式有误：" + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 模板简写格式：[ { "字段名": "取值来源", ... } ]
        /// 每个键值对展开为一条规则；SourceType 按取值来源推断。
        /// </summary>
        public static bool TryParseTemplateJson(string json, out List<UploadRule> rules, out string error)
        {
            rules = null;
            error = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                error = "JSON 为空";
                return false;
            }

            JToken root = null;
            try
            {
                root = JToken.Parse(json);
            }
            catch (Exception ex)
            {
                // ★ 容错处理：用户可能漏写了对象的大括号，例如：[ "字段名": "取值" ]
                string fixedJson = TryFixMissingBraces(json);
                if (fixedJson != null)
                {
                    try { root = JToken.Parse(fixedJson); } catch { }
                }

                if (root == null)
                {
                    error = "JSON 格式有误：" + ex.Message;
                    return false;
                }
            }

            try
            {
                if (root.Type != JTokenType.Array)
                {
                    error = "模板格式必须是 JSON 数组";
                    return false;
                }

                var result = new List<UploadRule>();
                foreach (JToken item in root)
                {
                    if (item.Type != JTokenType.Object)
                    {
                        error = "模板格式每个元素必须是对象";
                        return false;
                    }

                    foreach (JProperty prop in ((JObject)item).Properties())
                    {
                        string sv = prop.Value.Type == JTokenType.String
                            ? (string)prop.Value
                            : prop.Value.ToString();

                        RuleSourceType st;
                        string actualValue;

                        // @ 前缀 = 显式常量
                        if (sv != null && sv.StartsWith("@"))
                        {
                            actualValue = sv.Substring(1);
                            st = RuleSourceType.Constant;
                        }
                        else
                        {
                            actualValue = sv;
                            st = InferSourceType(sv);
                        }

                        result.Add(new UploadRule
                        {
                            TargetField = prop.Name,
                            SourceType = st,
                            SourceValue = actualValue,
                            TargetType = "string",
                            Enabled = true
                        });
                    }
                }

                rules = result;
                return true;
            }
            catch (Exception ex)
            {
                error = "模板格式解析失败：" + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 最终报文模板格式：直接把想要生成的报文结构贴进来。
        /// 程序会自动把嵌套转为 a.b.c，数组转为 a[0].b。
        /// 如果值被 {} 包裹（如 "{carrier code}"），自动去除花括号并识别为取值。
        /// </summary>
        public static bool TryParseFinalTemplateJson(string json, out List<UploadRule> rules, out string error)
        {
            rules = null;
            error = null;

            if (string.IsNullOrWhiteSpace(json)) return false;

            try
            {
                JToken root = JToken.Parse(json);

                // 允许用户只写一个对象 {} 或者数组里包一个对象 [{}]
                JToken targetObj = root;
                if (root.Type == JTokenType.Array)
                {
                    if (((JArray)root).Count == 0) return false;
                    targetObj = ((JArray)root)[0];
                }

                if (targetObj.Type != JTokenType.Object)
                {
                    error = "报文模板必须是一个 JSON 对象";
                    return false;
                }

                var result = new List<UploadRule>();
                FlattenJson(targetObj, "", result);

                if (result.Count == 0)
                {
                    error = "未从模板中解析到任何字段";
                    return false;
                }

                rules = result;
                return true;
            }
            catch
            {
                return false; // 解析失败不报错，走最后的统一异常抛出
            }
        }

        private static void FlattenJson(JToken token, string prefix, List<UploadRule> rules)
        {
            if (token is JObject obj)
            {
                foreach (JProperty prop in obj.Properties())
                {
                    string newPrefix = string.IsNullOrEmpty(prefix) ? prop.Name : prefix + "." + prop.Name;
                    FlattenJson(prop.Value, newPrefix, rules);
                }
            }
            else if (token is JArray arr)
            {
                for (int i = 0; i < arr.Count; i++)
                {
                    FlattenJson(arr[i], prefix + "[" + i + "]", rules);
                }
            }
            else
            {
                // 基础类型（String, Number, Bool）
                string value = token.ToString();
                string actualValue = value;
                RuleSourceType type = RuleSourceType.Constant;

                // 如果是 {xxx} 格式，自动去除花括号并识别为属性或PLC
                if (value.StartsWith("{") && value.EndsWith("}") && value.Length >= 2)
                {
                    actualValue = value.Substring(1, value.Length - 2).Trim();
                    type = InferSourceType(actualValue);
                }
                else
                {
                    type = RuleSourceType.Constant;
                }

                rules.Add(new UploadRule
                {
                    TargetField = prefix,
                    SourceValue = actualValue,
                    SourceType = type,
                    TargetType = "string",
                    Enabled = true
                });
            }
        }

        private static string TryFixMissingBraces(string json)
        {
            string trimmed = (json ?? string.Empty).Trim();
            if (!trimmed.StartsWith("[") || !trimmed.EndsWith("]"))
                return null;

            string inner = trimmed.Substring(1, trimmed.Length - 2).Trim();
            if (string.IsNullOrWhiteSpace(inner)) return null;
            if (inner.StartsWith("{") || inner.StartsWith("[")) return null;
            if (!inner.Contains(":")) return null;

            return "[{" + inner + "}]";
        }

        private static bool IsKnownUploadRuleField(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return string.Equals(name, "TargetField", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "SourceType", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "SourceValue", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "TargetType", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "StringLength", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Format", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "DefaultValue", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "IsRequired", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Enabled", StringComparison.OrdinalIgnoreCase);
        }

        private static RuleSourceType InferSourceType(string sourceValue)
        {
            if (string.IsNullOrWhiteSpace(sourceValue)) return RuleSourceType.Constant;
            if (sourceValue.TrimStart().StartsWith("PLC(", StringComparison.OrdinalIgnoreCase))
                return RuleSourceType.PlcTag;
            return RuleSourceType.Property;
        }
    }

    public sealed class UploadRule
    {
        [JsonProperty("TargetField")]
        public string TargetField { get; set; }

        [JsonProperty("SourceType")]
        [JsonConverter(typeof(StringEnumConverter))]
        public RuleSourceType SourceType { get; set; }

        [JsonProperty("SourceValue")]
        public string SourceValue { get; set; }

        [JsonProperty("TargetType")]
        public string TargetType { get; set; }

        [JsonProperty("StringLength")]
        public int? StringLength { get; set; }

        [JsonProperty("Format")]
        public string Format { get; set; }

        [JsonProperty("DefaultValue")]
        public string DefaultValue { get; set; }

        [JsonProperty("IsRequired")]
        public bool IsRequired { get; set; }

        [JsonProperty("Enabled")]
        public bool Enabled { get; set; }

        public UploadRule()
        {
            SourceType = RuleSourceType.Property;
            TargetType = "string";
            Enabled = true;
        }
    }

    public enum RuleSourceType
    {
        Property = 0,
        PlcTag = 1,
        Constant = 2,
        Expression = 3
    }
}
