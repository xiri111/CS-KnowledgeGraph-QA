using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;
using KnowledgeQA.Core.NLU;

namespace KnowledgeQA.Core.Dialogue;

/// <summary>
/// 答案生成器 - 根据意图和查询结果生成自然语言回答
/// </summary>
public class AnswerGenerator
{
    private readonly KnowledgeGraphStore _graph;

    public AnswerGenerator(KnowledgeGraphStore graph)
    {
        _graph = graph;
    }

    /// <summary>
    /// 根据意图和链接的实体生成答案
    /// </summary>
    public Answer Generate(IntentType intent, Dictionary<string, GraphEntity> linkedEntities, string rawInput)
    {
        try
        {
            return intent switch
            {
                IntentType.QueryTeacher => GenerateTeacherAnswer(linkedEntities),
                IntentType.QueryCoursesOfTeacher => GenerateCoursesOfTeacherAnswer(linkedEntities),
                IntentType.QueryPrerequisite => GeneratePrerequisiteAnswer(linkedEntities),
                IntentType.QueryClassroom => GenerateClassroomAnswer(linkedEntities),
                IntentType.QueryTime => GenerateTimeAnswer(linkedEntities),
                IntentType.QueryCourse => GenerateCourseInfoAnswer(linkedEntities),
                IntentType.QueryCoursesOfCollege => GenerateCoursesOfCollegeAnswer(linkedEntities),
                IntentType.QueryCollegeInfo => GenerateCollegeInfoAnswer(linkedEntities),
                IntentType.QueryTeacherInfo => GenerateTeacherInfoAnswer(linkedEntities),
                IntentType.Greeting => new Answer { Text = "你好！我是课程知识问答助手，你可以问我关于课程、教师、教室、时间等问题。输入\"帮助\"查看更多用法。", Success = true },
                IntentType.Help => new Answer { Text = GetHelpText(), Success = true },
                _ => new Answer { Text = "抱歉，我没有理解你的问题。你可以试试问我：\n· 数据结构是谁教的？\n· 操作系统的先修课是什么？\n· 编译原理在哪个教室？\n· 计算机网络什么时候上课？", Success = false }
            };
        }
        catch (Exception ex)
        {
            return new Answer
            {
                Text = $"生成答案时出现错误：{ex.Message}",
                Success = false
            };
        }
    }

    private Answer GenerateTeacherAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CourseName, out var courseEntity) || courseEntity is not Course course)
            return MissingEntityAnswer("课程");

        // 查找教授该课程的教师
        var teacherRelations = _graph.GetIncomingRelations(course.Id)
            .Where(r => r.RelationType == "teaches")
            .ToList();

        if (teacherRelations.Count == 0)
            return new Answer { Text = $"暂无《{course.Name}》的授课教师信息。", Success = true };

        var teacherNames = teacherRelations
            .Select(r => _graph.GetEntity(r.SourceId))
            .Where(e => e != null)
            .Select(e => e!.Name)
            .ToList();

        var teacherInfo = teacherNames.Count == 1
            ? teacherNames[0]
            : string.Join("、", teacherNames);

        return new Answer
        {
            Text = $"《{course.Name}》由{teacherInfo}授课。",
            Success = true,
            RelatedEntities = teacherRelations.Select(r => _graph.GetEntity(r.SourceId)).Where(e => e != null).Cast<GraphEntity>().ToList()
        };
    }

    private Answer GenerateCoursesOfTeacherAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.TeacherName, out var teacherEntity) || teacherEntity is not Teacher teacher)
            return MissingEntityAnswer("教师");

        var courses = _graph.GetOutgoingRelations(teacher.Id)
            .Where(r => r.RelationType == "teaches")
            .Select(r => _graph.GetEntity(r.TargetId))
            .Where(e => e != null)
            .Cast<GraphEntity>()
            .ToList();

        if (courses.Count == 0)
            return new Answer { Text = $"暂无{teacher.Name}的授课信息。", Success = true };

        var courseNames = courses.Select(c => $"《{c.Name}》").ToList();
        return new Answer
        {
            Text = $"{teacher.Name}{teacher.Title}开设了以下课程：{string.Join("、", courseNames)}。",
            Success = true,
            RelatedEntities = courses
        };
    }

    private Answer GeneratePrerequisiteAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CourseName, out var courseEntity) || courseEntity is not Course course)
            return MissingEntityAnswer("课程");

        var prerequisites = _graph.GetOutgoingRelations(course.Id)
            .Where(r => r.RelationType == "prerequisite")
            .Select(r => _graph.GetEntity(r.TargetId))
            .Where(e => e != null)
            .Cast<GraphEntity>()
            .ToList();

        if (prerequisites.Count == 0)
            return new Answer { Text = $"《{course.Name}》没有先修课程要求。", Success = true };

        var prereqNames = prerequisites.Select(p => $"《{p.Name}》").ToList();
        return new Answer
        {
            Text = $"《{course.Name}》的先修课程是：{string.Join("、", prereqNames)}。",
            Success = true,
            RelatedEntities = prerequisites
        };
    }

    private Answer GenerateClassroomAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CourseName, out var courseEntity) || courseEntity is not Course course)
            return MissingEntityAnswer("课程");

        var classroomRelation = _graph.GetOutgoingRelations(course.Id)
            .FirstOrDefault(r => r.RelationType == "located_in");

        if (classroomRelation == null)
            return new Answer { Text = $"暂无《{course.Name}》的上课地点信息。", Success = true };

        var classroom = _graph.GetEntity(classroomRelation.TargetId) as Classroom;
        if (classroom == null)
            return new Answer { Text = $"暂无《{course.Name}》的上课地点信息。", Success = true };

        return new Answer
        {
            Text = $"《{course.Name}》在{classroom.Name}上课，该教室为{classroom.RoomType}教室，容量{classroom.Capacity}人。",
            Success = true,
            RelatedEntities = new List<GraphEntity> { classroom }
        };
    }

    private Answer GenerateTimeAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CourseName, out var courseEntity) || courseEntity is not Course course)
            return MissingEntityAnswer("课程");

        var timeRelation = _graph.GetOutgoingRelations(course.Id)
            .FirstOrDefault(r => r.RelationType == "scheduled_at");

        if (timeRelation == null)
            return new Answer { Text = $"暂无《{course.Name}》的上课时间信息。", Success = true };

        var timeSlot = _graph.GetEntity(timeRelation.TargetId) as TimeSlot;
        if (timeSlot == null)
            return new Answer { Text = $"暂无《{course.Name}》的上课时间信息。", Success = true };

        return new Answer
        {
            Text = $"《{course.Name}》的上课时间是{timeSlot}。",
            Success = true,
            RelatedEntities = new List<GraphEntity> { timeSlot }
        };
    }

    private Answer GenerateCourseInfoAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CourseName, out var courseEntity) || courseEntity is not Course course)
            return MissingEntityAnswer("课程");

        return new Answer
        {
            Text = $"《{course.Name}》（{course.CourseId}）：{course.Description}\n学分：{course.Credits}，学时：{course.Hours}。",
            Success = true,
            RelatedEntities = new List<GraphEntity> { course }
        };
    }

    private Answer GenerateCoursesOfCollegeAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CollegeName, out var collegeEntity) || collegeEntity is not College college)
            return MissingEntityAnswer("学院");

        var courses = _graph.GetIncomingRelations(college.Id)
            .Where(r => r.RelationType == "belongs_to")
            .Select(r => _graph.GetEntity(r.SourceId))
            .Where(e => e != null)
            .Cast<GraphEntity>()
            .ToList();

        if (courses.Count == 0)
            return new Answer { Text = $"暂无{college.Name}的课程信息。", Success = true };

        var courseNames = courses.Select(c => c.Name).ToList();
        return new Answer
        {
            Text = $"{college.Name}开设了以下课程：{string.Join("、", courseNames)}。",
            Success = true,
            RelatedEntities = courses
        };
    }

    private Answer GenerateCollegeInfoAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.CollegeName, out var collegeEntity) || collegeEntity is not College college)
            return MissingEntityAnswer("学院");

        return new Answer
        {
            Text = $"{college.Name}：地址：{college.Address}，电话：{college.Phone}。",
            Success = true,
            RelatedEntities = new List<GraphEntity> { college }
        };
    }

    private Answer GenerateTeacherInfoAnswer(Dictionary<string, GraphEntity> linked)
    {
        if (!linked.TryGetValue(SlotFiller.SlotTypes.TeacherName, out var teacherEntity) || teacherEntity is not Teacher teacher)
            return MissingEntityAnswer("教师");

        return new Answer
        {
            Text = $"{teacher.Name}，{teacher.Title}，办公室：{teacher.Office}，邮箱：{teacher.Email}。",
            Success = true,
            RelatedEntities = new List<GraphEntity> { teacher }
        };
    }

    private static Answer MissingEntityAnswer(string entityType) =>
        new()
        {
            Text = $"请告诉我你想查询的{entityType}名称。例如：\"数据结构的{entityType}是什么？\"",
            Success = false
        };

    private static string GetHelpText() =>
        "我可以回答以下类型的问题：\n\n" +
        "📚 课程相关：\n" +
        "  · 数据结构是谁教的？\n" +
        "  · 操作系统的先修课是什么？\n" +
        "  · 编译原理在哪个教室？\n" +
        "  · 计算机网络什么时候上课？\n" +
        "  · 介绍一下人工智能\n\n" +
        "👨‍🏫 教师相关：\n" +
        "  · 张三老师教什么课？\n" +
        "  · 李四老师的邮箱是什么？\n\n" +
        "🏫 学院相关：\n" +
        "  · 计算机学院有哪些课？\n" +
        "  · 计算机学院的地址是什么？";
}
