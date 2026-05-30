namespace KnowledgeQA.Core.Models;

/// <summary>
/// 教师实体
/// </summary>
public class Teacher : GraphEntity
{
    public Teacher() => Type = "Teacher";

    /// <summary>职称</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>邮箱</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>办公室</summary>
    public string Office { get; set; } = string.Empty;
}
