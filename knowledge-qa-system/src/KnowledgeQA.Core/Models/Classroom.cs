namespace KnowledgeQA.Core.Models;

/// <summary>
/// 教室实体
/// </summary>
public class Classroom : GraphEntity
{
    public Classroom() => Type = "Classroom";

    /// <summary>容量</summary>
    public int Capacity { get; set; }

    /// <summary>类型（多媒体/普通/实验室）</summary>
    public string RoomType { get; set; } = string.Empty;
}
