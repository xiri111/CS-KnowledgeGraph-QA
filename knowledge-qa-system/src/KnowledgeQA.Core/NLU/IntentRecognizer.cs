using System.Text.RegularExpressions;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.Core.NLU;

/// <summary>
/// 意图识别器 - 基于正则表达式的意图分类
/// </summary>
public class IntentRecognizer
{
    /// <summary>
    /// 意图规则：每个意图对应一组正则模式，以及优先级权重
    /// </summary>
    private readonly List<(IntentType Intent, Regex Pattern, double Priority)> _rules = new();

    public IntentRecognizer()
    {
        InitializeRules();
    }

    /// <summary>
    /// 识别用户输入的意图
    /// </summary>
    public IntentType Recognize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return IntentType.Unknown;

        var trimmed = input.Trim();

        // 检查打招呼
        if (Regex.IsMatch(trimmed, @"^(你好|hi|hello|嗨|hey)", RegexOptions.IgnoreCase))
            return IntentType.Greeting;

        // 检查帮助
        if (Regex.IsMatch(trimmed, @"^(帮助|help|怎么用|使用说明)", RegexOptions.IgnoreCase))
            return IntentType.Help;

        // 按优先级匹配
        foreach (var (intent, pattern, _) in _rules)
        {
            if (pattern.IsMatch(trimmed))
                return intent;
        }

        return IntentType.Unknown;
    }

    /// <summary>
    /// 识别意图并返回置信度
    /// </summary>
    public (IntentType Intent, double Confidence) RecognizeWithConfidence(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return (IntentType.Unknown, 0);

        var trimmed = input.Trim();

        // 检查打招呼（优先级最高）
        if (Regex.IsMatch(trimmed, @"^(你好|hi|hello|嗨|hey)", RegexOptions.IgnoreCase))
            return (IntentType.Greeting, 1.0);

        // 检查帮助
        if (Regex.IsMatch(trimmed, @"^(帮助|help|怎么用|使用说明)", RegexOptions.IgnoreCase))
            return (IntentType.Help, 1.0);

        // 对每个意图计算匹配分数
        var bestIntent = IntentType.Unknown;
        var bestScore = 0.0;

        foreach (var (intent, pattern, priority) in _rules)
        {
            var match = pattern.Match(trimmed);
            if (match.Success)
            {
                // 匹配长度占输入长度的比例 * 优先级权重 作为置信度
                var score = (double)match.Value.Length / trimmed.Length * priority;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestIntent = intent;
                }
            }
        }

        // 置信度归一化
        var confidence = Math.Min(bestScore * 3, 1.0);
        return (bestIntent, confidence);
    }

    private void InitializeRules()
    {
        // ===== 高优先级：先修课（必须在课程查询之前） =====
        AddRule(IntentType.QueryPrerequisite, @"(先修|前置|前提|需要先学|要先学|基础课|先行课)", 2.0);

        // ===== 查询教师的所有课程（必须在查询课程教师之前，因为更具体） =====
        AddRule(IntentType.QueryCoursesOfTeacher, @"(老师|教师|教授|讲师).*(教什么|开什么|什么课|哪些课|课程)|还教", 1.5);

        // ===== 查询课程教师 =====
        AddRule(IntentType.QueryTeacher, @"(谁|哪个老师|哪位老师).*(教|授|上|讲)|.*(教|授|上|讲).*(谁|哪个老师|哪位老师|教师|老师)");

        // ===== 查询上课地点 =====
        AddRule(IntentType.QueryClassroom, @"(在哪|哪里|哪个教室|地点|教室|上课地点|位置)");

        // ===== 查询上课时间 =====
        AddRule(IntentType.QueryTime, @"(什么时候|几点|时间|上课时间|哪天|周几|星期几|节)");

        // ===== 查询学院课程 =====
        AddRule(IntentType.QueryCoursesOfCollege, @"(学院).*(课|课程|专业)|.*(课|课程).*(学院)");

        // ===== 查询课程信息 =====
        AddRule(IntentType.QueryCourse, @"(介绍|简介|信息|学分|学时|什么课|关于|了解)");

        // ===== 查询学院信息 =====
        AddRule(IntentType.QueryCollegeInfo, @"(学院|系).*(地址|电话|在哪|信息|介绍)|.*(地址|电话).*(学院|系)");

        // ===== 查询教师信息 =====
        AddRule(IntentType.QueryTeacherInfo, @"(老师|教师|教授).*(邮箱|办公室|职称|信息|介绍)|.*(邮箱|办公室|职称).*(老师|教师|教授)");
    }

    private void AddRule(IntentType intent, string pattern, double priority = 1.0)
    {
        _rules.Add((intent, new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled), priority));
    }
}
