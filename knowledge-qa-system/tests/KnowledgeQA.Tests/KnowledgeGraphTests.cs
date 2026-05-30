using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Tests;

public class KnowledgeGraphTests : IAsyncLifetime
{
    private KnowledgeGraphStore _graph = null!;
    private string _dataDir = null!;

    public async Task InitializeAsync()
    {
        _graph = new KnowledgeGraphStore();
        // 使用项目中的Data目录
        _dataDir = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data");

        // 如果Data目录不存在（测试运行时），尝试从项目目录找
        if (!Directory.Exists(_dataDir))
        {
            _dataDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    "..", "..", "..", "..", "..",
                    "src", "KnowledgeQA.Core", "Data"));
        }

        if (Directory.Exists(_dataDir))
        {
            await _graph.LoadFromDirectoryAsync(_dataDir);
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public void LoadFromDirectory_ShouldLoadEntities()
    {
        // 如果数据目录不存在则跳过
        if (!Directory.Exists(_dataDir)) return;

        Assert.True(_graph.EntityCount > 0, "应该加载到实体");
        Assert.True(_graph.RelationCount > 0, "应该加载到关系");
    }

    [Fact]
    public void GetEntityById_ShouldReturnCorrectEntity()
    {
        if (!Directory.Exists(_dataDir)) return;

        var entity = _graph.GetEntity("C001");
        Assert.NotNull(entity);
        Assert.Equal("数据结构", entity!.Name);
        Assert.Equal("Course", entity.Type);
    }

    [Fact]
    public void GetEntitiesByType_ShouldReturnCorrectType()
    {
        if (!Directory.Exists(_dataDir)) return;

        var courses = _graph.GetEntitiesByType<Course>();
        Assert.NotEmpty(courses);
        Assert.All(courses, c => Assert.Equal("Course", c.Type));
    }

    [Fact]
    public void GetEntitiesByName_ShouldFindByName()
    {
        if (!Directory.Exists(_dataDir)) return;

        var results = _graph.GetEntitiesByName("张三");
        Assert.NotEmpty(results);
        Assert.Contains(results, e => e.Name == "张三");
    }

    [Fact]
    public void GetNeighbors_ShouldReturnTeachers()
    {
        if (!Directory.Exists(_dataDir)) return;

        // C001(数据结构) 的教师应该是 T001(张三)
        var related = _graph.GetNeighbors("C001", "teaches");
        Assert.NotEmpty(related);
    }

    [Fact]
    public void MultiHopQuery_ShouldTraverseGraph()
    {
        if (!Directory.Exists(_dataDir)) return;

        // 从T001出发，沿teaches关系走1步
        var result = _graph.MultiHopQuery("T001", "teaches", 1);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void SearchByKeywords_ShouldFindRelevantEntities()
    {
        if (!Directory.Exists(_dataDir)) return;

        var results = _graph.SearchByKeywords("数据结构");
        Assert.NotEmpty(results);
    }

    [Fact]
    public void AddAndRemoveEntity_ShouldWork()
    {
        var graph = new KnowledgeGraphStore();
        var course = new Course { Id = "TEST01", Name = "测试课程", Credits = 2 };

        graph.AddEntity(course);
        Assert.Equal(1, graph.EntityCount);

        var retrieved = graph.GetEntity("TEST01");
        Assert.NotNull(retrieved);

        graph.RemoveEntity("TEST01");
        Assert.Equal(0, graph.EntityCount);
    }

    [Fact]
    public void AddAndRemoveRelation_ShouldWork()
    {
        var graph = new KnowledgeGraphStore();
        var c1 = new Course { Id = "C1", Name = "课程1" };
        var c2 = new Course { Id = "C2", Name = "课程2" };
        graph.AddEntity(c1);
        graph.AddEntity(c2);

        var rel = new Relation { Id = "R1", SourceId = "C1", TargetId = "C2", RelationType = "prerequisite" };
        graph.AddRelation(rel);
        Assert.Equal(1, graph.RelationCount);

        var related = graph.GetNeighbors("C1", "prerequisite");
        Assert.Single(related);

        graph.RemoveRelation("R1");
        Assert.Equal(0, graph.RelationCount);
    }
}
