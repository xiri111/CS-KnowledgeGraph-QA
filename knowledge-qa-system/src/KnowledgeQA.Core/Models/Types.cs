namespace KnowledgeQA.Core.Models;

/// <summary>
/// 意图类型枚举
/// </summary>
public enum IntentType
{
    Unknown,            // 无法识别
    QueryTeacher,       // 查询课程教师
    QueryCourse,        // 查询课程信息
    QueryClassroom,     // 查询上课地点
    QueryTime,          // 查询上课时间
    QueryPrerequisite,  // 查询先修课
    QueryCoursesOfTeacher, // 查询教师的所有课程
    QueryCoursesOfCollege, // 查询学院的课程
    QueryCollegeInfo,   // 查询学院信息
    QueryTeacherInfo,   // 查询教师信息
    Greeting,           // 打招呼
    Help,               // 求助
}

/// <summary>
/// 语言理解结果
/// </summary>
public class NLUResult
{
    /// <summary>识别出的意图</summary>
    public IntentType Intent { get; set; } = IntentType.Unknown;

    /// <summary>意图置信度 (0-1)</summary>
    public double Confidence { get; set; }

    /// <summary>提取的槽位（实体名 -> 槽位类型）</summary>
    public Dictionary<string, string> Slots { get; set; } = new();

    /// <summary>原始用户输入</summary>
    public string RawText { get; set; } = string.Empty;
}

/// <summary>
/// 对话状态
/// </summary>
public enum DialogueState
{
    Start,          // 初始状态
    WaitingInput,   // 等待用户输入
    NeedsClarification, // 需要澄清
    AnswerReady,    // 答案就绪
    Error,          // 出错
}

/// <summary>
/// 系统回答
/// </summary>
public class Answer
{
    public string Text { get; set; } = string.Empty;
    public bool Success { get; set; } = true;
    public List<GraphEntity> RelatedEntities { get; set; } = new();
}
