using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.KnowledgeGraph;

/// <summary>
/// 知识图谱 - 核心数据结构，使用邻接表存储图
/// 大量使用LINQ进行图查询
/// </summary>
public class KnowledgeGraphStore
{
    /// <summary>实体字典：ID -> 实体</summary>
    private readonly Dictionary<string, GraphEntity> _entities = new();

    /// <summary>关系列表</summary>
    private readonly List<Relation> _relations = new();

    /// <summary>名称到实体的索引（支持模糊查找）</summary>
    private readonly Dictionary<string, List<GraphEntity>> _nameIndex = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>倒排索引：关键词 -> 实体ID集合</summary>
    private readonly InvertedIndex _invertedIndex = new();

    /// <summary>所有实体</summary>
    public IReadOnlyList<GraphEntity> Entities => _entities.Values.ToList().AsReadOnly();

    /// <summary>所有关系</summary>
    public IReadOnlyList<Relation> Relations => _relations.AsReadOnly();

    /// <summary>实体数量</summary>
    public int EntityCount => _entities.Count;

    /// <summary>关系数量</summary>
    public int RelationCount => _relations.Count;

    // ========== 数据加载 ==========

    /// <summary>
    /// 从数据加载器异步加载知识图谱
    /// </summary>
    public async Task LoadFromDirectoryAsync(string dataDirectory)
    {
        var loader = new JsonDataLoader();
        var (entities, relations) = await loader.LoadAsync(dataDirectory);

        _entities.Clear();
        _relations.Clear();
        _nameIndex.Clear();
        _invertedIndex.Clear();

        foreach (var entity in entities)
        {
            AddEntity(entity);
        }

        foreach (var relation in relations)
        {
            AddRelation(relation);
        }
    }

    // ========== 实体操作 ==========

    /// <summary>
    /// 添加实体
    /// </summary>
    public void AddEntity(GraphEntity entity)
    {
        if (string.IsNullOrEmpty(entity.Id))
            throw new ArgumentException("实体ID不能为空", nameof(entity));

        _entities[entity.Id] = entity;

        // 更新名称索引
        if (!_nameIndex.ContainsKey(entity.Name))
            _nameIndex[entity.Name] = new List<GraphEntity>();
        _nameIndex[entity.Name].Add(entity);

        // 更新倒排索引
        _invertedIndex.AddEntity(entity);
    }

    /// <summary>
    /// 根据ID获取实体
    /// </summary>
    public GraphEntity? GetEntity(string id) =>
        _entities.TryGetValue(id, out var entity) ? entity : null;

    /// <summary>
    /// 根据名称查找实体（精确匹配）
    /// </summary>
    public List<GraphEntity> GetEntitiesByName(string name) =>
        _nameIndex.TryGetValue(name, out var list) ? list.ToList() : new List<GraphEntity>();

    /// <summary>
    /// 根据类型获取所有实体 - 使用LINQ
    /// </summary>
    public List<T> GetEntitiesByType<T>() where T : GraphEntity =>
        _entities.Values.OfType<T>().ToList();

    /// <summary>
    /// 模糊搜索实体 - 使用LINQ
    /// </summary>
    public List<GraphEntity> SearchEntities(string keyword) =>
        _entities.Values
            .Where(e => e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>
    /// 删除实体
    /// </summary>
    public bool RemoveEntity(string id)
    {
        if (!_entities.TryGetValue(id, out var entity))
            return false;

        _entities.Remove(id);

        // 移除名称索引
        if (_nameIndex.TryGetValue(entity.Name, out var nameList))
        {
            nameList.RemoveAll(e => e.Id == id);
            if (nameList.Count == 0)
                _nameIndex.Remove(entity.Name);
        }

        // 移除相关关系
        _relations.RemoveAll(r => r.SourceId == id || r.TargetId == id);

        // 移除倒排索引
        _invertedIndex.RemoveEntity(id);

        return true;
    }

    // ========== 关系操作 ==========

    /// <summary>
    /// 添加关系
    /// </summary>
    public void AddRelation(Relation relation)
    {
        if (string.IsNullOrEmpty(relation.Id))
            throw new ArgumentException("关系ID不能为空", nameof(relation));

        _relations.Add(relation);
    }

    /// <summary>
    /// 获取从某实体出发的所有关系 - 使用LINQ
    /// </summary>
    public List<Relation> GetOutgoingRelations(string entityId) =>
        _relations.Where(r => r.SourceId == entityId).ToList();

    /// <summary>
    /// 获取指向某实体的所有关系 - 使用LINQ
    /// </summary>
    public List<Relation> GetIncomingRelations(string entityId) =>
        _relations.Where(r => r.TargetId == entityId).ToList();

    /// <summary>
    /// 获取两个实体之间的特定类型关系 - 使用LINQ
    /// </summary>
    public List<Relation> GetRelations(string sourceId, string targetId, string? relationType = null) =>
        _relations.Where(r =>
            r.SourceId == sourceId &&
            r.TargetId == targetId &&
            (relationType == null || r.RelationType == relationType))
        .ToList();

    /// <summary>
    /// 获取某类型的所有关系 - 使用LINQ
    /// </summary>
    public List<Relation> GetRelationsByType(string relationType) =>
        _relations.Where(r => r.RelationType == relationType).ToList();

    /// <summary>
    /// 删除关系
    /// </summary>
    public bool RemoveRelation(string relationId)
    {
        var index = _relations.FindIndex(r => r.Id == relationId);
        if (index < 0) return false;
        _relations.RemoveAt(index);
        return true;
    }

    // ========== 图查询（多跳推理） ==========

    /// <summary>
    /// 获取实体的邻居（通过关系连接的实体）- 使用LINQ
    /// </summary>
    public List<GraphEntity> GetNeighbors(string entityId, string? relationType = null)
    {
        var outgoing = _relations
            .Where(r => r.SourceId == entityId && (relationType == null || r.RelationType == relationType))
            .Select(r => GetEntity(r.TargetId))
            .Where(e => e != null)
            .Cast<GraphEntity>();

        var incoming = _relations
            .Where(r => r.TargetId == entityId && (relationType == null || r.RelationType == relationType))
            .Select(r => GetEntity(r.SourceId))
            .Where(e => e != null)
            .Cast<GraphEntity>();

        return outgoing.Concat(incoming).Distinct().ToList();
    }

    /// <summary>
    /// 多跳查询：从起始实体出发，沿指定关系类型走N步到达的实体
    /// 使用LINQ + 递归
    /// </summary>
    public List<GraphEntity> MultiHopQuery(string startEntityId, string relationType, int maxHops)
    {
        if (maxHops <= 0) return new List<GraphEntity>();

        var visited = new HashSet<string> { startEntityId };
        var current = new List<string> { startEntityId };
        var result = new List<GraphEntity>();

        for (int hop = 0; hop < maxHops; hop++)
        {
            var next = current
                .SelectMany(id => _relations
                    .Where(r => r.SourceId == id && r.RelationType == relationType)
                    .Select(r => r.TargetId))
                .Where(id => !visited.Contains(id))
                .Distinct()
                .ToList();

            foreach (var id in next)
            {
                visited.Add(id);
                var entity = GetEntity(id);
                if (entity != null)
                    result.Add(entity);
            }

            current = next;
        }

        return result;
    }

    // ========== 倒排索引检索 ==========

    /// <summary>
    /// 通过关键词搜索实体（使用倒排索引）
    /// </summary>
    public List<GraphEntity> SearchByKeywords(string query) =>
        _invertedIndex.Search(query, _entities);
}
