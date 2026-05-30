using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.KnowledgeGraph;

/// <summary>
/// 倒排索引 - 关键词到实体ID的映射，加速文本检索
/// 使用LINQ进行集合运算
/// </summary>
public class InvertedIndex
{
    /// <summary>关键词 -> 实体ID集合</summary>
    private readonly Dictionary<string, HashSet<string>> _index = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>实体ID -> 该实体的所有关键词</summary>
    private readonly Dictionary<string, HashSet<string>> _entityKeywords = new();

    /// <summary>
    /// 将实体加入倒排索引
    /// </summary>
    public void AddEntity(GraphEntity entity)
    {
        var keywords = ExtractKeywords(entity);
        _entityKeywords[entity.Id] = keywords;

        foreach (var keyword in keywords)
        {
            if (!_index.ContainsKey(keyword))
                _index[keyword] = new HashSet<string>();
            _index[keyword].Add(entity.Id);
        }
    }

    /// <summary>
    /// 从索引中移除实体
    /// </summary>
    public void RemoveEntity(string entityId)
    {
        if (!_entityKeywords.TryGetValue(entityId, out var keywords)) return;

        foreach (var keyword in keywords)
        {
            if (_index.TryGetValue(keyword, out var ids))
            {
                ids.Remove(entityId);
                if (ids.Count == 0)
                    _index.Remove(keyword);
            }
        }

        _entityKeywords.Remove(entityId);
    }

    /// <summary>
    /// 搜索：返回包含查询中最多关键词的实体，按相关度排序
    /// 使用LINQ
    /// </summary>
    public List<GraphEntity> Search(string query, Dictionary<string, GraphEntity> entityLookup)
    {
        var queryTerms = Tokenize(query);
        if (queryTerms.Count == 0) return new List<GraphEntity>();

        // 计算每个实体的匹配分数
        var scores = queryTerms
            .Where(term => _index.ContainsKey(term))
            .SelectMany(term => _index[term].Select(id => (id, term)))
            .GroupBy(x => x.id)
            .Select(g => (EntityId: g.Key, Score: g.Count()))
            .OrderByDescending(x => x.Score)
            .ToList();

        return scores
            .Select(s => entityLookup.TryGetValue(s.EntityId, out var e) ? e : null)
            .Where(e => e != null)
            .Cast<GraphEntity>()
            .ToList();
    }

    public void Clear()
    {
        _index.Clear();
        _entityKeywords.Clear();
    }

    // ========== 私有方法 ==========

    /// <summary>
    /// 从实体中提取关键词
    /// </summary>
    private HashSet<string> ExtractKeywords(GraphEntity entity)
    {
        var keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 名称分词
        foreach (var token in Tokenize(entity.Name))
            keywords.Add(token);

        // 类型
        keywords.Add(entity.Type);

        // 根据不同类型提取额外关键词
        switch (entity)
        {
            case Course c:
                keywords.Add(c.CourseId);
                foreach (var token in Tokenize(c.Description))
                    keywords.Add(token);
                break;
            case Teacher t:
                keywords.Add(t.Title);
                break;
            case Classroom cr:
                keywords.Add(cr.RoomType);
                break;
            case College col:
                foreach (var token in Tokenize(col.Address))
                    keywords.Add(token);
                break;
        }

        return keywords;
    }

    /// <summary>
    /// 简单中文分词：按字符拆分 + 保留英文单词
    /// </summary>
    private static List<string> Tokenize(string text)
    {
        var tokens = new List<string>();

        if (string.IsNullOrWhiteSpace(text)) return tokens;

        // 提取英文单词和数字
        var matches = System.Text.RegularExpressions.Regex.Matches(text, @"[a-zA-Z0-9]+");
        foreach (System.Text.RegularExpressions.Match m in matches)
        {
            tokens.Add(m.Value.ToLower());
        }

        // 提取中文字符（每个字作为一个token，也保留2-gram）
        var chineseChars = System.Text.RegularExpressions.Regex.Matches(text, @"[\u4e00-\u9fff]+");
        foreach (System.Text.RegularExpressions.Match m in chineseChars)
        {
            var segment = m.Value;
            // 单字
            foreach (char c in segment)
                tokens.Add(c.ToString());
            // 2-gram（更好的中文匹配）
            for (int i = 0; i < segment.Length - 1; i++)
                tokens.Add(segment.Substring(i, 2));
        }

        return tokens;
    }
}
