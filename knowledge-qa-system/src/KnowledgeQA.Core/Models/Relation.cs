namespace KnowledgeQA.Core.Models;

/// <summary>
/// 图谱关系 - 连接两个实体的有向边
/// </summary>
public class Relation
{
    /// <summary>关系唯一ID</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>起始实体ID</summary>
    public string SourceId { get; set; } = string.Empty;

    /// <summary>目标实体ID</summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>关系类型（如 teaches, prerequisite, located_in 等）</summary>
    public string RelationType { get; set; } = string.Empty;

    /// <summary>关系属性（可选，如学年、学期等）</summary>
    public Dictionary<string, string> Properties { get; set; } = new();

    public override string ToString() => $"({SourceId})-[{RelationType}]->({TargetId})";
}
