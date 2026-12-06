---
typora-root-url: ./
---

# MesManger — MES 报文管理

基于 C# WinForms（.NET Framework + Sunny.UI）的 MES 报文配置与生成工具。
通过可视化界面维护**上传地址 + JSON 规则**，运行时按规则从 **PLC** 或 **程序内静态数据（MseUPdata）** 取值，组装成目标 JSON 报文，供上位机上传 MES。

---

## 目录

- [功能概览](#功能概览)
- [项目结构](#项目结构)
- [整体架构与数据流](#整体架构与数据流)
- [核心逻辑详解](#核心逻辑详解)
  - [1. 配置加载与保存（Core.Load / Core.Save）](#1-配置加载与保存)
  - [2. 规则解析管线（三种格式自动识别）](#2-规则解析管线)
  - [3. 取值逻辑（ResolveValueAsync）](#3-取值逻辑)
  - [4. 类型转换与空值兜底（BuildPayloadAsync）](#4-类型转换与空值兜底)
  - [5. 报文组装（AssignByPath 嵌套路径写入）](#5-报文组装)
  - [6. PLC 读取（PlcAccessService）](#6-plc-读取)
  - [7. 规则编辑器（RuleJsonEditorForm）](#7-规则编辑器)
- [取值规则说明](#取值规则说明)
- [配置文件](#配置文件)
- [外部集成（作为类库调用）](#外部集成)
- [依赖](#依赖)

---

![1](/1.PNG)

![2](/2.PNG)

## 功能概览

- **上传地址管理**：主窗体动态增删多条上传地址项，每条地址独立绑定一套 JSON 规则
- **规则编辑器**：支持三种规则写法（标准 / 简写 / 报文模板），所见即所得保存原文
- **规则校验**：一键校验 JSON 结构、PLC 表达式、TargetType 合法性、属性路径命中
- **速查表**：PLC 点位备注表 + MseUPdata 属性路径表（反射自动生成，备注可持久化）
- **心跳配置**：独立的心跳地址、周期（Time）、超时（Timeout）与心跳规则
- **报文预览**：按当前规则读取真实 PLC / 属性数据，生成实际上传报文并弹窗预览
- **配置持久化**：JSON 文件存放于程序目录 `Config/`，损坏时安全降级

## 项目结构

| 文件 | 职责 |
|------|------|
| `MesManerge.cs` | 主窗体：心跳地址、上传地址列表管理，配置保存，报文预览入口 |
| `Address.cs` | 单条上传地址的用户控件（URL 展示 + 打开规则编辑器） |
| `RuleJsonEditorForm.cs` | 规则编辑器；同文件内含 `RuleJsonConverter`（格式互转）与 `UploadRule`（规则实体） |
| `RuleHelpForm.cs` | 规则编写说明窗体（内容在 resx 的 `txtHelp.Text`） |
| `Core.cs` | 静态核心：配置读写、规则解析、取值、类型转换、报文组装 |
| `PlcAccessService.cs` | PLC 只读访问服务，委托注入式，与具体 PLC 通讯库解耦 |
| `DataClass.cs` | 中转数据静态类 `MseUPdata` 与 `DataClass`（name/value 对） |

## 整体架构与数据流

```
                        ┌─────────────────────────────────────────┐
                        │              MesManerge (主窗体)          │
                        │  地址列表管理 / 心跳配置 / 预览 / 保存       │
                        └───────┬─────────────────────┬───────────┘
                                │ 编辑规则             │ 预览/取数
                                ▼                     ▼
                 ┌──────────────────────┐   ┌──────────────────────┐
                 │  RuleJsonEditorForm  │   │        Core          │
                 │  编辑 / 校验 / 速查表  │   │  Load/Save           │
                 └───────┬──────────────┘   │  TryParseRules       │
                         │ 规则 JSON        │  BuildPayloadAsync   │
                         ▼                  └───────┬──────────────┘
                 ┌──────────────────────┐           │ 逐条规则取值
                 │   RuleJsonConverter  │           ▼
                 │ 标准/简写/模板 →      │   ┌──────────────────────┐
                 │ List<UploadRule>     │   │   ResolveValueAsync  │
                 └──────────────────────┘   │  PLC → 属性 → 常量    │
                                            └───┬───────────┬──────┘
                                                │           │
                                                ▼           ▼
                                     ┌───────────────┐  ┌──────────┐
                                     │PlcAccessService│  │MseUPdata │
                                     │ (委托注入)      │  │(静态数据) │
                                     └───────┬───────┘  └──────────┘
                                             │ 由宿主注入
                                             ▼
                                     实际 PLC 通讯库（本项目外）
```

**一次报文生成的完整链路**：

```
Core.GetJsonData(index / RulerUrl / RulerHeartbeat)
  → GeneratePayloadJsonAsync(item)
      → TryParseRules(item.Rulee)            // 规则 JSON → List<UploadRule>
      → BuildPayloadAsync(rules)             // 逐条规则：
          → ResolveValueAsync(rule)          //   取值（PLC/属性/常量）
          → ConvertByTargetType(...)         //   类型转换 + 格式化 + 截断
          → DefaultValue / IsRequired 兜底   //   空值处理
          → AssignByPath(payload, ...)       //   按路径写入嵌套字典
      → SerializePayload(payload)            // 字典 → 格式化 JSON 字符串
```

## 核心逻辑详解

### 1. 配置加载与保存

**`Core.Load()`**（程序启动 / 主窗体构造时调用）：

- 主配置 `mes_manager_config.json`：文件不存在 → 空列表；文件为空或反序列化失败 → **catch 降级为空列表**（文件损坏不让程序起不来）
- 心跳配置 `mes_manager_heartbeat_config.json`：存在则反序列化，**不存在或解析为 null 时保证 `_HearURL = new RulerHeartbeat()`**，避免空引用

**`Core.Save()`**（点保存 / 编辑器保存时调用）：

- 自动创建 `Config/` 目录
- 主配置与心跳配置**在同一个 try 中依次写入**（UTF-8 无 BOM、缩进格式）
- 任一写入失败 → `UIMessageBox.ShowError` 弹窗提示具体异常

### 2. 规则解析管线

`Core.TryParseRules(json)` 按以下顺序依次尝试，**先成功先返回**：

```
输入 JSON 文本
  │
  ├─ ① TryParseRulesJson（标准格式）
  │     必须是数组，且至少一个元素含 TargetField 等标准字段
  │     → 反序列化为 List<UploadRule>
  │     → 校验：TargetField 必填（缺失时 IsRequired 报错 / 否则告警忽略）
  │            启用中的规则 TargetField 不允许重复（不区分大小写）
  │
  ├─ ② TryParseTemplateJson（简写格式 [{"字段": "来源"}]）
  │     附带容错：漏写对象大括号时自动补全为 [{ ... }]
  │     每个键值对展开为一条规则：
  │       值以 @ 开头 → Constant（去掉 @）
  │       值以 PLC( 开头 → PlcTag
  │       其余 → Property
  │     默认 TargetType = string，Enabled = true
  │
  └─ ③ TryParseFinalTemplateJson（报文模板 {"a": {"b": "c"}}）
        允许 {} 或 [{}]；FlattenJson 递归展开：
        嵌套对象 → a.b.c 路径；数组 → a[0].b 路径
        叶值被 {} 包裹 → 取数表达式（推断 Property/PlcTag）
        叶值无 {} → 常量
```

三种格式**统一产出 `List<UploadRule>`**，后续生成逻辑不感知用户用的是哪种写法。

### 3. 取值逻辑

`ResolveValueAsync(rule)` 按优先级取值：

```
SourceValue 去空白，为空 → null
  │
  ├─ ① SourceType == PlcTag，或文本能被 PLC 正则解析
  │     → 解析 PLC(地址, 长度, 类型)
  │     → PlcAccessService.TryReadAsync(地址, 类型, 长度)
  │     → 读取失败直接抛异常（不静默）
  │
  ├─ ② TryResolvePropertyPath：按路径反射取值
  │     → 首段为 null 时从静态类 MseUPdata 的公共静态成员开始
  │     → 支持段下标：classdata[0].name
  │     → 支持通配：classdata[*].value
  │        遍历集合每个元素取子路径，
  │        结果用【逗号拼接成一个字符串】（注意：不是数组）
  │     → 区分「属性存在但值为 null」与「属性不存在」
  │
  └─ ③ 含 "." 或 "[" 但路径解析失败 → null
        其余 → 常量，SourceValue 原样返回
```

### 4. 类型转换与空值兜底

`BuildPayloadAsync` 对每条启用规则的处理顺序：

```
ResolveValueAsync 取原始值
  → ConvertByTargetType：按 TargetType 转换
      数值族：int/uint/long/short/ushort/float/double/decimal
      bool："true"/"1"/非 0 数值 → true
      datetime：有 Format 时按 ParseExact 精确解析
      string：IFormattable 数值可按 Format 格式化；
              超过 StringLength 时截断
  → 值为空（null 或纯空白字符串）且 DefaultValue 非空
      → 用 DefaultValue 再走一次类型转换
  → 仍为空且 IsRequired = true
      → 抛异常「必填字段 [xxx] 值为空」，整条报文生成失败
  → AssignByPath 写入报文
```

### 5. 报文组装

`AssignByPath(payload, targetField, value)` 把扁平路径写成嵌套结构：

- 按 `.` 分段，每段用正则解析出 `名称` 和可选 `[下标]`
- 无下标：中间层自动创建 `Dictionary`，末段直接赋值
  `header.station` → `{ "header": { "station": v } }`
- 有下标：自动创建 `List`，**下标不足时补 null**
  `classdata[1].name` → `{ "classdata": [ null, { "name": v } ] }`
- 键名比较**不区分大小写**（`OrdinalIgnoreCase`）

### 6. PLC 读取

`PlcAccessService` 与具体 PLC 通讯库**完全解耦**，宿主通过委托注入：

```csharp
public delegate Task<object> PlcReadDelegate(string address, string type, CancellationToken ct);
public delegate Task<string>  PlcReadStringDelegate(string address, int length, CancellationToken ct);
```

`TryReadAsync(地址, 类型, 长度)` 内部流程：

```
地址为空 → Fail
读取前对委托做【快照】（lock 保护），避免异步过程中被外部更换
类型为 string → 走定长字符串读取委托
  → 返回值 TrimEnd('\0', ' ')，只清尾部填充，保留前导内容
其他类型 → 走常规读取委托，返回后按类型名二次转换
  （整型经 double 中转，兼容 PLC 侧返回的浮点原始值）
超时/取消 → Fail("超时或已取消")；其他异常 → Fail(异常消息)
整个流程不抛异常，用 PlcReadResult.Success / Error 传递结果
```

### 7. 规则编辑器

`RuleJsonEditorForm` 有两种打开方式（两个构造函数）：

- `new RuleJsonEditorForm(index)` — 编辑第 index 条上传地址的规则
- `new RuleJsonEditorForm(Core._HearURL)` — 编辑心跳规则（心跳模式）

打开时：

- 显示规则**原文**（所见即所得），同时尝试解析确认合法性
- 加载两个速查表：
  - PLC 表：来自 `mes_manager_plc_config.json` 的「表达式 → 备注」字典
  - 属性表：**反射 MseUPdata 自动生成**全部可用路径（静态类用 Static 绑定、
    嵌套复杂类型递归深入、集合属性展开为 `[0]` 和 `[*]` 两种形式），
    再与备注文件中的额外路径合并去重

「校验」按钮（只读不落盘）：

- 三种格式解析失败 → 报错
- PLC 表达式格式检查；SourceType 与表达式不一致 → 提示
- PLC 类型与 TargetType 不同族（如 int vs string）→ 提示可能转换失败
- Property 类型且看起来像路径的值，未命中 MseUPdata → 提示
- TargetType 不在支持列表 → 报错

「保存规则」：**先解析校验，通过后才写入 `Core.RulerUrls[index].Rulee`**
并落盘；有告警时弹确认框，用户确认后继续。

## 取值规则说明

### 取值来源（SourceType）

| 来源 | 写法 | 说明 |
|------|------|------|
| PLC 点位 | `PLC(D200, 1, int)` | 地址、长度、类型三参数，不加引号 |
| 属性路径 | `carriercode` / `classdata[0].name` / `classdata[*].value` | 反射 `MseUPdata`；`[*]` 为逗号拼接**字符串** |
| 常量 | 直接写字面量；简写格式用 `@` 前缀 | 原样写入 |

### 目标字段（TargetField）

- `header.station` → 嵌套对象
- `classdata[0].name` → 数组 + 对象，下标不足自动补 null

### 规则字段（标准格式）

| 字段 | 说明 |
|------|------|
| `TargetField` | 目标字段路径（必填，不可重复，不区分大小写） |
| `SourceType` | `Property` / `PlcTag` / `Constant` / `Expression` |
| `SourceValue` | 取值来源表达式 |
| `TargetType` | string / int / uint / long / short / ushort / float / double / decimal / bool / datetime |
| `StringLength` | 字符串最大长度，超出截断 |
| `Format` | 格式化（数值、日期；datetime 按 Format 精确解析） |
| `DefaultValue` | 取值为空时兜底，兜底值同样走类型转换 |
| `IsRequired` | 取空时整条报文生成失败，避免残缺报文 |
| `Enabled` | false 时跳过该条 |

### 三种写法示例

**标准格式**

```json
[
  {
    "TargetField": "carriercode",
    "SourceType": "Property",
    "SourceValue": "carriercode",
    "TargetType": "string",
    "IsRequired": true,
    "Enabled": true
  }
]
```

**简写格式**（`@` = 常量）

```json
[
  { "carriercode": "carriercode", "line": "@L01", "temp": "PLC(D200, 1, float)" }
]
```

**报文模板格式**（`{}` 包裹 = 取数表达式）

```json
{
  "carriercode": "{carriercode}",
  "header": { "station": "{step}" },
  "classdata": [ { "name": "{classdata[0].name}", "value": "{classdata[0].value}" } ]
}
```

## 配置文件

位于程序运行目录 `Config/`，UTF-8（无 BOM）JSON：

| 文件 | 内容 |
|------|------|
| `mes_manager_config.json` | 上传地址 + 规则列表 |
| `mes_manager_heartbeat_config.json` | 心跳地址、周期、超时、心跳规则 |
| `mes_manager_plc_config.json` | PLC 点位备注速查表 |
| `mes_manager_property_config.json` | 属性路径备注速查表 |

> 注意：程序安装在 `Program Files` 等受保护目录时，`Config/` 可能无写入权限。

## 外部集成（作为类库调用）

```csharp
// 1. 注入 PLC 读取委托（与具体 PLC 通讯库解耦）
Core.plcSever = new PlcAccessService(
    readFunc:       async (addr, type, ct) => await MyPlc.ReadAsync(addr, type),
    readStringFunc: async (addr, len, ct)  => await MyPlc.ReadStringAsync(addr, len));

// 2. 加载配置
Core.Load();

// 3. 填入产线数据
MseUPdata.carriercode  = "CARRIER001";
MseUPdata.serialnumber = "SN123456";
MseUPdata.step         = "OP10";
MseUPdata.classdata    = new List<DataClass> {
    new DataClass { name = "temp", value = "25.6" }
};

// 4. 生成报文（三种方式，索引越界返回"索引越界"）
string json1 = await Core.GetJsonData(0);              // 按索引
string json2 = await Core.GetJsonData(rulerUrl);       // 按上传地址项
string json3 = await Core.GetJsonData(Core._HearURL);  // 心跳报文

// 返回值约定：
//   规则为空    → "（未配置规则）"
//   解析失败    → "规则解析失败: ..."
//   生成失败    → "生成失败: ..."（如必填字段为空、PLC 读取失败）
//   成功        → 格式化后的报文 JSON
```

## 依赖

- .NET Framework（WinForms）
- [Sunny.UI](https://gitee.com/yhuse/SunnyUI) — 界面控件库
- Newtonsoft.Json — JSON 序列化 / 解析

> `MseUPdata` 为静态类，单工位单线程设计；多工位并发场景需自行改造存储方式。
