using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;
using KnowledgeQA.Core.NLU;

namespace KnowledgeQA.Tests;

public class NLUTests : IAsyncLifetime
{
    private KnowledgeGraphStore _graph = null!;
    private IntentRecognizer _recognizer = null!;
    private SlotFiller _slotFiller = null!;
    private EntityLinker _entityLinker = null!;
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

        _recognizer = new IntentRecognizer();
        _slotFiller = new SlotFiller(_graph);
        _entityLinker = new EntityLinker(_graph);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // ========== 意图识别测试 ==========

    [Theory]
    [InlineData("数据结构是谁教的", IntentType.QueryTeacher)]
    [InlineData("哪个老师教操作系统", IntentType.QueryTeacher)]
    [InlineData("张三老师教什么课", IntentType.QueryCoursesOfTeacher)]
    [InlineData("操作系统的先修课是什么", IntentType.QueryPrerequisite)]
    [InlineData("数据结构在哪个教室上课", IntentType.QueryClassroom)]
    [InlineData("计算机网络什么时候上课", IntentType.QueryTime)]
    [InlineData("计算机学院有哪些课", IntentType.QueryCoursesOfCollege)]
    [InlineData("介绍一下人工智能", IntentType.QueryCourse)]
    [InlineData("你好", IntentType.Greeting)]
    [InlineData("帮助", IntentType.Help)]
    public void RecognizeIntent_ShouldReturnCorrectIntent(string input, IntentType expected)
    {
        var result = _recognizer.Recognize(input);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void RecognizeWithConfidence_ShouldReturnHighConfidenceForClearInput()
    {
        var (intent, confidence) = _recognizer.RecognizeWithConfidence("数据结构是谁教的");
        Assert.Equal(IntentType.QueryTeacher, intent);
        Assert.True(confidence > 0.5, $"置信度应该大于0.5，实际为{confidence}");
    }

    // ========== 槽位填充测试 ==========

    [Fact]
    public void FillSlots_ShouldExtractCourseName()
    {
        if (!Directory.Exists(_dataDir)) return;

        var slots = _slotFiller.FillSlots("数据结构是谁教的", IntentType.QueryTeacher);
        Assert.True(slots.ContainsKey(SlotFiller.SlotTypes.CourseName), "应该提取到课程名");
        Assert.Equal("数据结构", slots[SlotFiller.SlotTypes.CourseName]);
    }

    [Fact]
    public void FillSlots_ShouldExtractTeacherName()
    {
        if (!Directory.Exists(_dataDir)) return;

        var slots = _slotFiller.FillSlots("张三老师教什么课", IntentType.QueryCoursesOfTeacher);
        Assert.True(slots.ContainsKey(SlotFiller.SlotTypes.TeacherName), "应该提取到教师名");
        Assert.Equal("张三", slots[SlotFiller.SlotTypes.TeacherName]);
    }

    [Fact]
    public void FillSlots_ShouldExtractCollegeName()
    {
        if (!Directory.Exists(_dataDir)) return;

        var slots = _slotFiller.FillSlots("计算机学院有哪些课", IntentType.QueryCoursesOfCollege);
        Assert.True(slots.ContainsKey(SlotFiller.SlotTypes.CollegeName), "应该提取到学院名");
    }

    // ========== 实体链接测试 ==========

    [Fact]
    public void Link_ShouldLinkCourseNameToEntity()
    {
        if (!Directory.Exists(_dataDir)) return;

        var slots = new Dictionary<string, string>
        {
            { SlotFiller.SlotTypes.CourseName, "数据结构" }
        };

        var linked = _entityLinker.Link(slots);
        Assert.True(linked.ContainsKey(SlotFiller.SlotTypes.CourseName));
        Assert.IsType<Course>(linked[SlotFiller.SlotTypes.CourseName]);
        Assert.Equal("C001", linked[SlotFiller.SlotTypes.CourseName].Id);
    }

    [Fact]
    public void Link_ShouldLinkTeacherNameToEntity()
    {
        if (!Directory.Exists(_dataDir)) return;

        var slots = new Dictionary<string, string>
        {
            { SlotFiller.SlotTypes.TeacherName, "张三" }
        };

        var linked = _entityLinker.Link(slots);
        Assert.True(linked.ContainsKey(SlotFiller.SlotTypes.TeacherName));
        Assert.IsType<Teacher>(linked[SlotFiller.SlotTypes.TeacherName]);
    }
}
