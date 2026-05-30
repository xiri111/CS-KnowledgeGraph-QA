using KnowledgeQA.Core.Dialogue;
using KnowledgeQA.Core.KnowledgeGraph;

namespace KnowledgeQA.Tests;

public class DialogueTests : IAsyncLifetime
{
    private KnowledgeGraphStore _graph = null!;
    private DialogueManager _dialogue = null!;
    private string _dataDir = null!;

    public async Task InitializeAsync()
    {
        _graph = new KnowledgeGraphStore();
        _dataDir = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..", "..", "..",
            "src", "KnowledgeQA.Core", "Data");

        if (!Directory.Exists(_dataDir))
        {
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        }

        if (Directory.Exists(_dataDir))
        {
            await _graph.LoadFromDirectoryAsync(_dataDir);
        }

        _dialogue = new DialogueManager(_graph);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public void ProcessInput_Greeting_ShouldReturnGreeting()
    {
        var answer = _dialogue.ProcessInput("你好");
        Assert.True(answer.Success);
        Assert.Contains("你好", answer.Text);
    }

    [Fact]
    public void ProcessInput_QueryTeacher_ShouldReturnTeacherName()
    {
        if (!Directory.Exists(_dataDir)) return;

        var answer = _dialogue.ProcessInput("数据结构是谁教的");
        Assert.True(answer.Success, $"查询失败: {answer.Text}");
        Assert.Contains("张三", answer.Text);
    }

    [Fact]
    public void ProcessInput_QueryPrerequisite_ShouldReturnPrerequisites()
    {
        if (!Directory.Exists(_dataDir)) return;

        var answer = _dialogue.ProcessInput("操作系统的先修课是什么");
        Assert.True(answer.Success, $"查询失败: {answer.Text}");
        Assert.Contains("数据结构", answer.Text);
    }

    [Fact]
    public void ProcessInput_QueryClassroom_ShouldReturnClassroom()
    {
        if (!Directory.Exists(_dataDir)) return;

        var answer = _dialogue.ProcessInput("数据结构在哪个教室上课");
        Assert.True(answer.Success, $"查询失败: {answer.Text}");
    }

    [Fact]
    public void ProcessInput_MultiTurn_ShouldResolvePronoun()
    {
        if (!Directory.Exists(_dataDir)) return;

        // 第一轮：查询数据结构的教师
        var answer1 = _dialogue.ProcessInput("数据结构是谁教的");
        Assert.True(answer1.Success);

        // 第二轮：用"他"指代上一轮的教师
        var answer2 = _dialogue.ProcessInput("他还教什么课");
        Assert.True(answer2.Success, $"多轮对话失败: {answer2.Text}");
        Assert.Contains("操作系统", answer2.Text);
    }

    [Fact]
    public void ProcessInput_Help_ShouldReturnHelpText()
    {
        var answer = _dialogue.ProcessInput("帮助");
        Assert.True(answer.Success);
        Assert.Contains("课程", answer.Text);
    }

    [Fact]
    public void ProcessInput_Unknown_ShouldReturnFallback()
    {
        var answer = _dialogue.ProcessInput("今天天气怎么样");
        Assert.False(answer.Success);
    }
}
