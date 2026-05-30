using System.Text.Json;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.KnowledgeGraph;

/// <summary>
/// JSON数据加载器 - 使用异步编程和JSON序列化加载知识数据
/// </summary>
public class JsonDataLoader
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// 异步从目录加载所有知识数据
    /// </summary>
    public async Task<(List<GraphEntity> Entities, List<Relation> Relations)> LoadAsync(string dataDirectory)
    {
        if (!Directory.Exists(dataDirectory))
            throw new DirectoryNotFoundException($"数据目录不存在: {dataDirectory}");

        var entities = new List<GraphEntity>();

        // 并行异步加载各类实体（分别await避免协变问题）
        var coursesTask = LoadEntitiesAsync<Course>(Path.Combine(dataDirectory, "courses.json"));
        var teachersTask = LoadEntitiesAsync<Teacher>(Path.Combine(dataDirectory, "teachers.json"));
        var classroomsTask = LoadEntitiesAsync<Classroom>(Path.Combine(dataDirectory, "classrooms.json"));
        var collegesTask = LoadEntitiesAsync<College>(Path.Combine(dataDirectory, "colleges.json"));
        var timeslotsTask = LoadEntitiesAsync<TimeSlot>(Path.Combine(dataDirectory, "timeslots.json"));

        await Task.WhenAll(coursesTask, teachersTask, classroomsTask, collegesTask, timeslotsTask);

        entities.AddRange(coursesTask.Result);
        entities.AddRange(teachersTask.Result);
        entities.AddRange(classroomsTask.Result);
        entities.AddRange(collegesTask.Result);
        entities.AddRange(timeslotsTask.Result);

        // 加载关系
        var relations = await LoadRelationsAsync(Path.Combine(dataDirectory, "relations.json"));

        return (entities, relations);
    }

    /// <summary>
    /// 异步加载实体列表
    /// </summary>
    private async Task<List<T>> LoadEntitiesAsync<T>(string filePath) where T : GraphEntity
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"数据文件不存在: {filePath}");

        var json = await File.ReadAllTextAsync(filePath);
        var entities = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions)
            ?? throw new InvalidDataException($"无法解析文件: {filePath}");

        return entities;
    }

    /// <summary>
    /// 异步加载关系列表
    /// </summary>
    private async Task<List<Relation>> LoadRelationsAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"数据文件不存在: {filePath}");

        var json = await File.ReadAllTextAsync(filePath);
        var relations = JsonSerializer.Deserialize<List<Relation>>(json, _jsonOptions)
            ?? throw new InvalidDataException($"无法解析文件: {filePath}");

        return relations;
    }

    /// <summary>
    /// 异步保存实体到JSON文件
    /// </summary>
    public async Task SaveEntitiesAsync<T>(List<T> entities, string filePath) where T : GraphEntity
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(entities, _jsonOptions);
        await File.WriteAllTextAsync(filePath, json);
    }

    /// <summary>
    /// 异步保存关系到JSON文件
    /// </summary>
    public async Task SaveRelationsAsync(List<Relation> relations, string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(relations, _jsonOptions);
        await File.WriteAllTextAsync(filePath, json);
    }
}
