using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.NLU;

/// <summary>
/// 实体链接器 - 将NLU提取的文本实体映射到知识图谱中的节点
/// 使用LINQ进行模糊匹配
/// </summary>
public class EntityLinker
{
    private readonly KnowledgeGraphStore _graph;

    public EntityLinker(KnowledgeGraphStore graph)
    {
        _graph = graph;
    }

    /// <summary>
    /// 将槽位中的实体名称链接到图谱实体
    /// </summary>
    public Dictionary<string, GraphEntity> Link(Dictionary<string, string> slots)
    {
        var linked = new Dictionary<string, GraphEntity>();

        foreach (var (slotType, slotValue) in slots)
        {
            var entity = LinkEntity(slotType, slotValue);
            if (entity != null)
                linked[slotType] = entity;
        }

        return linked;
    }

    /// <summary>
    /// 链接单个实体
    /// </summary>
    private GraphEntity? LinkEntity(string slotType, string name)
    {
        // 1. 精确匹配
        var exactMatch = _graph.GetEntitiesByName(name).FirstOrDefault();
        if (exactMatch != null) return exactMatch;

        // 2. 模糊匹配 - 使用LINQ
        var candidates = slotType switch
        {
            SlotFiller.SlotTypes.CourseName => _graph.GetEntitiesByType<Course>()
                .Cast<GraphEntity>().ToList(),
            SlotFiller.SlotTypes.TeacherName => _graph.GetEntitiesByType<Teacher>()
                .Cast<GraphEntity>().ToList(),
            SlotFiller.SlotTypes.CollegeName => _graph.GetEntitiesByType<College>()
                .Cast<GraphEntity>().ToList(),
            SlotFiller.SlotTypes.ClassroomName => _graph.GetEntitiesByType<Classroom>()
                .Cast<GraphEntity>().ToList(),
            _ => _graph.Entities.ToList()
        };

        // 包含匹配
        var containsMatch = candidates
            .FirstOrDefault(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        if (containsMatch != null) return containsMatch;

        // 被包含匹配
        var containedMatch = candidates
            .FirstOrDefault(e => name.Contains(e.Name, StringComparison.OrdinalIgnoreCase));
        if (containedMatch != null) return containedMatch;

        // 倒排索引搜索
        var searchResults = _graph.SearchByKeywords(name);
        return searchResults.FirstOrDefault();
    }
}
