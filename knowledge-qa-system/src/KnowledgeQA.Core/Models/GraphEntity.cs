namespace KnowledgeQA.Core.Models;

/// <summary>
/// 图谱实体基类 - 所有实体类型的抽象基类，体现OOP继承
/// </summary>
public abstract class GraphEntity
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; protected set; } = string.Empty;

    public override string ToString() => $"[{Type}] {Name}";

    public override bool Equals(object? obj) =>
        obj is GraphEntity other && Id == other.Id;

    public override int GetHashCode() => Id.GetHashCode();
}
