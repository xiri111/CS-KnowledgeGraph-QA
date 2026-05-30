# 基于领域知识图谱的智能问答系统 - 项目计划

## 一、项目概述

构建一个基于领域知识图谱的智能问答系统，用户以自然语言提问，系统通过意图识别、实体链接、知识图谱检索等步骤，返回精准答案。

**选择领域：** 大学课程知识域（贴近学生生活，数据易构造）

---

## 二、技术栈

| 类别 | 技术 | 用途 | 状态 |
|------|------|------|------|
| 语言 | C# / .NET 8 | 主开发语言 | ✅ |
| 必选项 | OOP | 整体架构设计（继承、多态、封装） | ✅ |
| 必选项 | 异常处理 | 全局异常捕获与友好提示 | ✅ |
| 可选项 | JSON | 知识数据存储与序列化 | ✅ |
| 可选项 | LINQ | 数据查询与过滤 | ✅ |
| 可选项 | 正则表达式 | 实体识别、意图匹配 | ✅ |
| 可选项 | 异步编程 | 文件IO异步加载 | ✅ |
| 可选项 | 单元测试 | xUnit 测试核心逻辑（32个用例） | ✅ |
| UI | WinForm | 桌面交互界面 | ✅ |
| UI | ConsoleApp | 控制台交互模式 | ✅ |
| 存储 | JSON文件 | 知识图谱存储 | ✅ |

---

## 三、系统架构

```
┌─────────────────────────────────────────────────┐
│              WinForm / Console UI                 │
│          (用户输入 / 结果展示 / 对话历史)          │
└──────────────────────┬──────────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────────┐
│              对话管理器 (DialogueManager)          │
│          (多轮对话状态机 / 上下文管理)              │
└──────────────────────┬──────────────────────────┘
                       │
          ┌────────────┼────────────┐
          ▼            ▼            ▼
┌──────────────┐ ┌──────────┐ ┌──────────────┐
│  语言理解模块  │ │ 答案生成  │ │  实体链接模块  │
│ (NLU Module) │ │          │ │              │
│ · 意图识别    │ │ · 模板化  │ │ · 精确匹配    │
│ · 槽位填充    │ │   生成    │ │ · 模糊匹配    │
│ · 正则引擎    │ │          │ │ · 倒排索引    │
└──────┬───────┘ └────┬─────┘ └──────┬───────┘
       │              │              │
       └──────────────┼──────────────┘
                      ▼
┌─────────────────────────────────────────────────┐
│        知识图谱 (KnowledgeGraphStore)             │
│                                                 │
│  · 实体 (课程/教师/教室/时间/学院)  30个           │
│  · 关系 (教授/先修/位于/属于/排课)  46条           │
│  · 倒排索引 (关键词→实体映射)                      │
│  · 多跳查询 (沿关系链遍历)                         │
└─────────────────────────────────────────────────┘
```

---

## 四、知识图谱 Schema 设计

### 实体类型
| 实体 | 示例 | 属性 |
|------|------|------|
| Course（课程） | 数据结构, 操作系统 | 学分, 学时, 课程号, 简介 |
| Teacher（教师） | 张三, 李四 | 职称, 邮箱, 办公室 |
| Classroom（教室） | 教1-101 | 容量, 类型(多媒体/普通) |
| College（学院） | 计算机学院 | 地址, 电话 |
| TimeSlot（时间段） | 周一3-4节 | 星期, 节次, 周次 |

### 关系类型
| 关系 | 起点 → 终点 | 示例 |
|------|-------------|------|
| teaches | Teacher → Course | 张三 教授 数据结构 |
| prerequisite | Course → Course | 数据结构 先修 C语言 |
| located_in | Course → Classroom | 数据结构 位于 教1-101 |
| belongs_to | Course → College | 数据结构 属于 计算机学院 |
| scheduled_at | Course → TimeSlot | 数据结构 上课时间 周一3-4节 |

---

## 五、项目结构

```
knowledge-qa-system/
├── KnowledgeQA.sln
├── src/
│   ├── KnowledgeQA.Core/              # 核心类库
│   │   ├── Models/                    # 实体模型 (OOP继承体系)
│   │   │   ├── GraphEntity.cs         # 抽象基类
│   │   │   ├── Course.cs
│   │   │   ├── Teacher.cs
│   │   │   ├── Classroom.cs
│   │   │   ├── College.cs
│   │   │   ├── TimeSlot.cs
│   │   │   ├── Relation.cs
│   │   │   └── Types.cs               # 意图/状态/答案类型
│   │   ├── KnowledgeGraph/            # 知识图谱
│   │   │   ├── KnowledgeGraphStore.cs # 图谱核心 (LINQ查询)
│   │   │   ├── JsonDataLoader.cs      # 异步JSON加载
│   │   │   └── InvertedIndex.cs       # 倒排索引
│   │   ├── NLU/                       # 语言理解 (正则表达式)
│   │   │   ├── IntentRecognizer.cs    # 意图识别
│   │   │   ├── SlotFiller.cs          # 槽位填充
│   │   │   └── EntityLinker.cs        # 实体链接
│   │   ├── Dialogue/                  # 对话管理
│   │   │   ├── DialogueManager.cs     # 多轮对话+指代消解
│   │   │   └── AnswerGenerator.cs     # 答案生成
│   │   └── Data/                      # JSON数据
│   │       ├── courses.json           # 10门课程
│   │       ├── teachers.json          # 5位教师
│   │       ├── classrooms.json        # 5个教室
│   │       ├── colleges.json          # 2个学院
│   │       ├── timeslots.json         # 8个时间段
│   │       └── relations.json         # 46条关系
│   ├── KnowledgeQA.WinForm/           # WinForm界面
│   │   ├── Program.cs                 # 入口+全局异常处理
│   │   └── Forms/
│   │       ├── MainForm.cs            # 主问答窗口
│   │       └── GraphViewForm.cs       # 知识图谱浏览器
│   └── KnowledgeQA.ConsoleApp/        # 控制台交互模式
│       └── Program.cs
└── tests/
    └── KnowledgeQA.Tests/             # 单元测试 (32个用例)
        ├── KnowledgeGraphTests.cs
        ├── NLUTests.cs
        └── DialogueTests.cs
```

---

## 六、技术亮点对照

| 课程要求 | 实现位置 | 说明 |
|----------|----------|------|
| **OOP** | Models/ 继承体系 | GraphEntity抽象基类 → 5种实体子类 |
| **OOP** | DialogueManager 组合 | 组合NLU/EntityLinker/AnswerGenerator |
| **JSON** | JsonDataLoader | JsonSerializer异步序列化/反序列化 |
| **LINQ** | KnowledgeGraphStore | Where/Select/SelectMany/Distinct/FirstOrDefault |
| **LINQ** | InvertedIndex.Search | 关键词→实体ID集合交并运算 |
| **正则表达式** | IntentRecognizer | 9种意图的正则模式匹配 |
| **正则表达式** | SlotFiller | 《》格式提取、中文姓名匹配 |
| **正则表达式** | InvertedIndex.Tokenize | 中英文分词 |
| **异步编程** | JsonDataLoader.LoadAsync | Task.WhenAll并行加载5类实体 |
| **异步编程** | KnowledgeGraphStore.LoadFromDirectoryAsync | async/await |
| **异常处理** | Program.cs | ThreadException/UnhandledException/UnobservedTaskException |
| **异常处理** | DialogueManager.ProcessInput | try-catch + 友好错误提示 |
| **单元测试** | 32个xUnit用例 | 知识图谱/NLU/对话管理全覆盖 |

---

## 七、示例对话（端到端验证通过）

```
用户: 数据结构是谁教的
系统: 《数据结构》由张三授课。

用户: 他还教什么课
系统: 张三教授开设了以下课程：《数据结构》、《操作系统》、《编译原理》。

用户: 操作系统的先修课是什么
系统: 《操作系统》的先修课程是：《数据结构》、《计算机组成原理》。

用户: 编译原理在哪个教室
系统: 《编译原理》在教1-203上课，该教室为普通教室，容量80人。

用户: 计算机网络什么时候上课
系统: 《计算机网络》的上课时间是周四 第3-4节 (1-16周)。

用户: 计算机学院有哪些课
系统: 计算机学院开设了以下课程：数据结构、操作系统、编译原理、计算机网络、人工智能、C语言程序设计、计算机组成原理、数据库系统、软件工程、离散数学。
```

