using System.Text.RegularExpressions;
using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.NLU;

/// <summary>
/// 槽位填充器 - 从用户输入中提取实体名称（课程名、教师名等）
/// 使用正则表达式 + 知识图谱实体匹配
/// </summary>
public class SlotFiller
{
    private readonly KnowledgeGraphStore _graph;

    /// <summary>槽位类型常量</summary>
    public static class SlotTypes
    {
        public const string CourseName = "course_name";
        public const string TeacherName = "teacher_name";
        public const string CollegeName = "college_name";
        public const string ClassroomName = "classroom_name";
    }

    public SlotFiller(KnowledgeGraphStore graph)
    {
        _graph = graph;
    }

    /// <summary>
    /// 从用户输入中提取槽位
    /// </summary>
    public Dictionary<string, string> FillSlots(string input, IntentType intent)
    {
        var slots = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(input)) return slots;

        // 1. 尝试精确匹配实体名称
        MatchEntityNames(input, slots);

        // 2. 根据意图补充特定槽位
        FillIntentSpecificSlots(input, intent, slots);

        return slots;
    }

    /// <summary>
    /// 通过实体名称匹配填充槽位
    /// </summary>
    private void MatchEntityNames(string input, Dictionary<string, string> slots)
    {
        // 匹配课程名
        var courses = _graph.GetEntitiesByType<Course>();
        foreach (var course in courses)
        {
            if (input.Contains(course.Name))
            {
                slots[SlotTypes.CourseName] = course.Name;
                break; // 取第一个匹配
            }
        }

        // 匹配教师名
        var teachers = _graph.GetEntitiesByType<Teacher>();
        foreach (var teacher in teachers)
        {
            if (input.Contains(teacher.Name))
            {
                slots[SlotTypes.TeacherName] = teacher.Name;
                break;
            }
        }

        // 匹配学院名
        var colleges = _graph.GetEntitiesByType<College>();
        foreach (var college in colleges)
        {
            if (input.Contains(college.Name))
            {
                slots[SlotTypes.CollegeName] = college.Name;
                break;
            }
        }

        // 匹配教室名
        var classrooms = _graph.GetEntitiesByType<Classroom>();
        foreach (var classroom in classrooms)
        {
            if (input.Contains(classroom.Name))
            {
                slots[SlotTypes.ClassroomName] = classroom.Name;
                break;
            }
        }
    }

    /// <summary>
    /// 根据意图类型使用正则提取特定槽位
    /// </summary>
    private void FillIntentSpecificSlots(string input, IntentType intent, Dictionary<string, string> slots)
    {
        switch (intent)
        {
            case IntentType.QueryTeacher:
            case IntentType.QueryClassroom:
            case IntentType.QueryTime:
            case IntentType.QueryPrerequisite:
            case IntentType.QueryCourse:
                // 如果还没有课程名，尝试用正则提取"《xxx》"格式的课程名
                if (!slots.ContainsKey(SlotTypes.CourseName))
                {
                    var match = Regex.Match(input, @"[《<](.+?)[》>]");
                    if (match.Success)
                        slots[SlotTypes.CourseName] = match.Groups[1].Value;
                }
                break;

            case IntentType.QueryCoursesOfTeacher:
            case IntentType.QueryTeacherInfo:
                if (!slots.ContainsKey(SlotTypes.TeacherName))
                {
                    // 尝试匹配常见中文姓名模式（2-3个中文字符）
                    var match = Regex.Match(input, @"([\u4e00-\u9fff]{2,3})(?=老师|教授|讲师)");
                    if (match.Success)
                        slots[SlotTypes.TeacherName] = match.Groups[1].Value;
                }
                break;

            case IntentType.QueryCoursesOfCollege:
            case IntentType.QueryCollegeInfo:
                if (!slots.ContainsKey(SlotTypes.CollegeName))
                {
                    var match = Regex.Match(input, @"([\u4e00-\u9fff]+学院|[\u4e00-\u9fff]+系)");
                    if (match.Success)
                        slots[SlotTypes.CollegeName] = match.Groups[1].Value;
                }
                break;
        }
    }
}
