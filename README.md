# 基于领域知识图谱的智能问答系统

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 8.0"/>
  <img src="https://img.shields.io/badge/C%23-12.0-239120?logo=csharp&logoColor=white" alt="C# 12"/>
  <img src="https://img.shields.io/badge/xUnit-Test-green?logo=dotnet&logoColor=white" alt="xUnit"/>
  <img src="https://img.shields.io/badge/WinForm-UI-blue?logo=windows&logoColor=white" alt="WinForm"/>
</p>

<p align="center">
  <b>面向大学课程领域的智能问答系统 | KBQA | 自然语言理解 | 知识图谱</b>
</p>

---

## 📖 项目简介

本项目是一个基于**领域知识图谱的智能问答系统（KBQA）**，采用 **C# / .NET 8** 开发。系统以大学课程知识域为应用场景，用户可通过自然语言与系统对话，系统通过意图识别、实体链接、知识图谱检索与多跳推理，返回精准答案。

相比传统搜索引擎，本系统能够直接给出结构化答案，支持**多轮对话**和**指代消解**，提供接近真人聊天的交互体验。

---

## ✨ 核心功能

| 功能模块 | 说明 |
|---------|------|
| 🧠 **意图识别** | 基于正则表达式的规则匹配，支持 9 种意图类别（查教师、查教室、查时间、查先修课等） |
| 🔗 **实体链接** | 精确匹配 + 模糊匹配 + 倒排索引检索，将用户输入映射到知识图谱实体 |
| 💬 **多轮对话** | 维护对话历史与上下文状态，支持流畅的连续提问 |
| 🎯 **指代消解** | 识别"他/她/它"等代词，自动继承上一轮对话中的实体 |
| 🔍 **多跳推理** | 沿知识图谱关系链进行 N 步遍历，支持间接关系查询 |
| 🖥️ **双端界面** | WinForm 桌面应用 + Console 控制台应用，满足不同场景需求 |
| 📊 **图谱可视化** | 内置知识图谱浏览器，直观查看实体与关系网络 |

---

## 🏗️ 系统架构

```
┌─────────────────────────────────────────────────────────┐
│              WinForm 桌面端 / Console 控制台               │
│                (用户输入 / 结果展示 / 对话历史)             │
└─────────────────────────┬───────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│              对话管理器 (DialogueManager)                  │
│           (多轮对话状态机 / 上下文管理 / 指代消解)           │
└─────────────────────────┬───────────────────────────────┘
                          │
            ┌─────────────┼─────────────┐
            ▼             ▼             ▼
┌───────────────┐ ┌──────────┐ ┌───────────────┐
│  语言理解模块   │ │ 答案生成  │ │  实体链接模块   │
│  (NLU Module) │ │          │ │               │
│ · 意图识别     │ │ · 模板化 │ │ · 精确匹配     │
│ · 槽位填充     │ │   生成   │ │ · 模糊匹配     │
│ · 正则引擎     │ │          │ │ · 倒排索引     │
└───────┬───────┘ └────┬─────┘ └───────┬───────┘
        │              │               │
        └──────────────┼───────────────┘
                       ▼
┌─────────────────────────────────────────────────────────┐
│        知识图谱 (KnowledgeGraphStore)                     │
│  · 5 类实体（课程/教师/教室/学院/时间）共 30 个            │
│  · 5 种关系（教授/先修/位于/属于/排课）共 46 条            │
│  · 倒排索引（关键词→实体映射）                             │
│  · 多跳查询（沿关系链遍历）                                │
└─────────────────────────────────────────────────────────┘
```

---

## 🛠️ 技术栈

| 类别 | 技术 | 用途 |
|------|------|------|
| 语言 | C# 12 / .NET 8 | 主开发语言与运行时 |
| 架构 | OOP（继承、多态、封装、组合） | 整体架构设计 |
| 数据 | JSON + `System.Text.Json` | 知识数据持久化存储 |
| 查询 | LINQ | 图查询、数据过滤、集合运算 |
| 匹配 | 正则表达式 | 意图识别、实体提取、中文分词 |
| 异步 | `async/await` + `Task.WhenAll` | 并行数据加载、避免 UI 阻塞 |
| 异常 | 全局 + 局部异常处理 | 友好错误提示与系统稳定性 |
| 测试 | xUnit | 32 个单元测试用例 |
| UI | WinForm | 桌面交互界面 |
| UI | Console | 控制台交互模式 |

---

## 🚀 快速开始

### 环境要求

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) 或更高版本
- Windows 操作系统（WinForm 界面需要）

### 克隆项目

```bash
git clone https://github.com/你的用户名/CS-KnowledgeGraph-QA.git
cd CS-KnowledgeGraph-QA
```

### 运行测试

```bash
dotnet test
```

### 运行 WinForm 桌面应用

```bash
dotnet run --project src/KnowledgeQA.WinForm
```

### 运行 Console 控制台应用

```bash
dotnet run --project src/KnowledgeQA.ConsoleApp
```

---

## 📂 项目结构

```
knowledge-qa-system/
├── KnowledgeQA.sln                          # 解决方案文件
├── src/
│   ├── KnowledgeQA.Core/                    # 核心类库
│   │   ├── Models/                          # 实体模型（OOP 继承体系）
│   │   │   ├── GraphEntity.cs               # 抽象基类
│   │   │   ├── Course.cs                    # 课程实体
│   │   │   ├── Teacher.cs                   # 教师实体
│   │   │   ├── Classroom.cs                 # 教室实体
│   │   │   ├── College.cs                   # 学院实体
│   │   │   ├── TimeSlot.cs                  # 时间段实体
│   │   │   ├── Relation.cs                  # 关系模型
│   │   │   └── Types.cs                     # 枚举类型（意图/状态/答案类型）
│   │   ├── KnowledgeGraph/                  # 知识图谱模块
│   │   │   ├── KnowledgeGraphStore.cs       # 图谱核心（邻接表 + LINQ 查询）
│   │   │   ├── JsonDataLoader.cs            # 异步 JSON 加载器
│   │   │   └── InvertedIndex.cs             # 倒排索引
│   │   ├── NLU/                             # 自然语言理解模块
│   │   │   ├── IntentRecognizer.cs          # 意图识别（正则规则）
│   │   │   ├── SlotFiller.cs                # 槽位填充
│   │   │   └── EntityLinker.cs              # 实体链接
│   │   ├── Dialogue/                        # 对话管理模块
│   │   │   ├── DialogueManager.cs           # 多轮对话 + 指代消解
│   │   │   └── AnswerGenerator.cs           # 模板化答案生成
│   │   └── Data/                            # JSON 知识数据
│   │       ├── courses.json                 # 10 门课程
│   │       ├── teachers.json                # 5 位教师
│   │       ├── classrooms.json              # 5 个教室
│   │       ├── colleges.json                # 2 个学院
│   │       ├── timeslots.json               # 8 个时间段
│   │       └── relations.json               # 46 条关系
│   ├── KnowledgeQA.WinForm/                 # WinForm 桌面应用
│   │   ├── Forms/
│   │   │   ├── MainForm.cs                  # 主问答窗口
│   │   │   └── GraphViewForm.cs             # 知识图谱浏览器
│   │   └── Program.cs                       # 入口 + 全局异常处理
│   └── KnowledgeQA.ConsoleApp/              # 控制台应用
│       └── Program.cs                       # 控制台交互入口
├── tests/
│   └── KnowledgeQA.Tests/                   # 单元测试项目（xUnit）
│       ├── KnowledgeGraphTests.cs           # 知识图谱测试
│       ├── NLUTests.cs                      # NLU 模块测试
│       └── DialogueTests.cs                 # 对话管理测试
└── README.md
```

---

## 💡 示例对话

### 单轮问答

```
用户: 数据结构是谁教的
系统: 《数据结构》由张三授课。

用户: 编译原理在哪个教室
系统: 《编译原理》在教1-203上课，该教室为普通教室，容量80人。

用户: 计算机网络什么时候上课
系统: 《计算机网络》的上课时间是周四 第3-4节 (1-16周)。
```

### 多轮对话（带指代消解）

```
用户: 数据结构是谁教的
系统: 《数据结构》由张三授课。

用户: 他还教什么课          ← "他" 指代上一轮中的 "张三"
系统: 张三教授开设了以下课程：《数据结构》、《操作系统》、《编译原理》。

用户: 操作系统的先修课是什么
系统: 《操作系统》的先修课程是：《数据结构》、《计算机组成原理》。

用户: 它的学分是多少        ← "它" 指代上一轮中的 "操作系统"
系统: 《操作系统》的学分为 4 学分，学时 64 小时。
```

### 多跳推理

```
用户: 数据结构有哪些间接先修课
系统: 通过多跳查询，《数据结构》的间接先修课程为：...(沿关系链遍历结果)

用户: 计算机学院有哪些课
系统: 计算机学院开设了以下课程：数据结构、操作系统、编译原理、
      计算机网络、人工智能、C语言程序设计、计算机组成原理、
      数据库系统、软件工程、离散数学。
```

---

## 📚 知识图谱 Schema

### 实体类型（5 类，共 30 个）

| 实体 | 数量 | 属性示例 |
|------|------|----------|
| **Course（课程）** | 10 | 课程号、学分、学时、简介 |
| **Teacher（教师）** | 5 | 职称、邮箱、办公室 |
| **Classroom（教室）** | 5 | 容量、类型（多媒体/普通） |
| **College（学院）** | 2 | 地址、电话 |
| **TimeSlot（时间段）** | 8 | 星期、节次、周次 |

### 关系类型（5 种，共 46 条）

| 关系 | 方向 | 示例 |
|------|------|------|
| `teaches` | Teacher → Course | 张三 教授 数据结构 |
| `prerequisite` | Course → Course | 数据结构 先修 C语言 |
| `located_in` | Course → Classroom | 数据结构 位于 教1-101 |
| `belongs_to` | Course → College | 数据结构 属于 计算机学院 |
| `scheduled_at` | Course → TimeSlot | 数据结构 上课时间 周一3-4节 |

---

## 🧪 测试覆盖

项目包含 **32 个 xUnit 单元测试**，覆盖三大核心模块：

- **KnowledgeGraphTests**：实体增删改查、关系查询、多跳推理、倒排索引检索
- **NLUTests**：意图识别准确率、槽位填充正确性、实体链接精度
- **DialogueTests**：多轮对话状态管理、指代消解逻辑、答案生成模板

运行测试：

```bash
dotnet test --verbosity normal
```

---

## 🎓 课程要求对照

本项目严格按照 C# 课程要求，充分实践了以下核心技术：

| 课程要求 | 实现位置 | 说明 |
|----------|----------|------|
| **OOP 继承与多态** | `Models/` 继承体系 | `GraphEntity` 抽象基类 → 5 种实体子类 |
| **OOP 组合** | `DialogueManager` | 组合 NLU / EntityLinker / AnswerGenerator |
| **JSON 序列化** | `JsonDataLoader` | `System.Text.Json` 异步序列化/反序列化 |
| **LINQ 查询** | `KnowledgeGraphStore` | `Where` / `Select` / `SelectMany` / `Distinct` / `FirstOrDefault` |
| **正则表达式** | `IntentRecognizer` / `SlotFiller` | 9 种意图匹配、中文姓名提取、《》格式识别 |
| **异步编程** | `JsonDataLoader.LoadAsync` | `Task.WhenAll` 并行加载 5 类 JSON 数据 |
| **异常处理** | `Program.cs` / `DialogueManager` | 全局异常捕获 + 友好错误提示 |
| **单元测试** | `KnowledgeQA.Tests/` | 32 个 xUnit 用例，覆盖核心逻辑 |

---

## 🔮 未来展望

- [ ] **深度学习 NLU**：引入 BERT 等预训练模型，提升开放域意图识别与实体抽取能力
- [ ] **图数据库迁移**：从内存存储迁移至 Neo4j，支持更大规模知识与复杂图算法
- [ ] **大模型融合**：结合 LLM 进行知识抽取、问答增强与多轮对话理解
- [ ] **Web 前端**：基于 Blazor 或 Vue 构建跨平台 Web 问答界面

---

## 📄 许可证

本项目为课程设计作品，仅供学习交流使用。

---

## 👤 作者

- **开发者**：张佳乐
- **学校**：（填写你的学校）

---

> 💬 **提示**：如果本项目对你有帮助，欢迎点个 ⭐ Star 支持一下！
