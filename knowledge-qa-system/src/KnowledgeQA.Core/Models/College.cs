namespace KnowledgeQA.Core.Models;

/// <summary>
/// 学院实体
/// </summary>
public class College : GraphEntity
{
    public College() => Type = "College";

    /// <summary>地址</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>电话</summary>
    public string Phone { get; set; } = string.Empty;
}
