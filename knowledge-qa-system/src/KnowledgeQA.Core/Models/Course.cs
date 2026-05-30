namespace KnowledgeQA.Core.Models;

/// <summary>
/// 课程实体
/// </summary>
public class Course : GraphEntity
{
    public Course() => Type = "Course";

    /// <summary>课程号</summary>
    public string CourseId { get; set; } = string.Empty;

    /// <summary>学分</summary>
    public int Credits { get; set; }

    /// <summary>学时</summary>
    public int Hours { get; set; }

    /// <summary>课程简介</summary>
    public string Description { get; set; } = string.Empty;
}
