using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;
using KnowledgeQA.Core.NLU;

namespace KnowledgeQA.Core.Dialogue;

/// <summary>
/// 对话管理器 - 管理多轮对话状态，支持指代消解
/// </summary>
public class DialogueManager
{
    private readonly IntentRecognizer _intentRecognizer;
    private readonly SlotFiller _slotFiller;
    private readonly EntityLinker _entityLinker;
    private readonly AnswerGenerator _answerGenerator;

    /// <summary>对话历史</summary>
    private readonly List<DialogueTurn> _history = new();

    /// <summary>当前对话状态</summary>
    private DialogueState _state = DialogueState.Start;

    /// <summary>上一轮链接的实体（用于指代消解）</summary>
    private Dictionary<string, GraphEntity> _lastLinkedEntities = new();

    /// <summary>对话历史记录</summary>
    public IReadOnlyList<DialogueTurn> History => _history.AsReadOnly();

    public DialogueManager(KnowledgeGraphStore graph)
    {
        _intentRecognizer = new IntentRecognizer();
        _slotFiller = new SlotFiller(graph);
        _entityLinker = new EntityLinker(graph);
        _answerGenerator = new AnswerGenerator(graph);
    }

    /// <summary>
    /// 处理用户输入，返回系统回答
    /// </summary>
    public Answer ProcessInput(string userInput)
    {
        try
        {
            _state = DialogueState.WaitingInput;

            // 1. 意图识别
            var (intent, confidence) = _intentRecognizer.RecognizeWithConfidence(userInput);

            // 2. 槽位填充
            var slots = _slotFiller.FillSlots(userInput, intent);

            // 3. 指代消解：如果当前轮缺少实体，尝试从上一轮继承
            ResolveCoreference(slots, intent);

            // 4. 实体链接
            var linkedEntities = _entityLinker.Link(slots);

            // 5. 生成答案
            var answer = _answerGenerator.Generate(intent, linkedEntities, userInput);

            // 6. 记录对话历史
            _history.Add(new DialogueTurn
            {
                UserInput = userInput,
                Intent = intent,
                Confidence = confidence,
                Slots = slots,
                LinkedEntities = linkedEntities,
                Answer = answer
            });

            // 7. 更新上下文
            if (linkedEntities.Count > 0)
                _lastLinkedEntities = new Dictionary<string, GraphEntity>(linkedEntities);

            _state = answer.Success ? DialogueState.AnswerReady : DialogueState.NeedsClarification;

            return answer;
        }
        catch (Exception ex)
        {
            _state = DialogueState.Error;
            return new Answer
            {
                Text = $"处理问题时出现错误：{ex.Message}。请重新描述你的问题。",
                Success = false
            };
        }
    }

    /// <summary>
    /// 指代消解 - 处理"他/她/它"等代词和省略实体的情况
    /// </summary>
    private void ResolveCoreference(Dictionary<string, string> slots, IntentType intent)
    {
        if (_lastLinkedEntities.Count == 0) return;

        // 检查是否包含代词或槽位为空
        var hasPronoun = slots.Count == 0 ||
            slots.Values.Any(v => v is "他" or "她" or "它" or "他的" or "她的" or "它的");

        if (!hasPronoun && slots.Count > 0) return;

        // 从上一轮继承实体
        // 如果问"他还教什么课"，上一轮查了教师，则继承教师
        if (intent == IntentType.QueryCoursesOfTeacher && !slots.ContainsKey(SlotFiller.SlotTypes.TeacherName))
        {
            // 优先从上一轮的linkedEntities中找教师
            if (_lastLinkedEntities.TryGetValue(SlotFiller.SlotTypes.TeacherName, out var teacher))
            {
                slots[SlotFiller.SlotTypes.TeacherName] = teacher.Name;
            }
            // 如果上一轮查的是"某课程的教师"，linkedEntities里只有CourseName
            // 那么从上一轮答案的RelatedEntities中找教师
            else if (_lastLinkedEntities.TryGetValue(SlotFiller.SlotTypes.CourseName, out var course))
            {
                // 从上一轮对话历史中找答案的相关实体
                var lastTurn = _history.LastOrDefault();
                if (lastTurn?.Answer.RelatedEntities != null)
                {
                    var teacherEntity = lastTurn.Answer.RelatedEntities
                        .FirstOrDefault(e => e is Teacher);
                    if (teacherEntity != null)
                        slots[SlotFiller.SlotTypes.TeacherName] = teacherEntity.Name;
                }
            }
        }

        // 如果问"它的先修课"，上一轮查了课程，则继承课程
        if ((intent == IntentType.QueryPrerequisite ||
             intent == IntentType.QueryClassroom ||
             intent == IntentType.QueryTime ||
             intent == IntentType.QueryTeacher ||
             intent == IntentType.QueryCourse) &&
            !slots.ContainsKey(SlotFiller.SlotTypes.CourseName))
        {
            if (_lastLinkedEntities.TryGetValue(SlotFiller.SlotTypes.CourseName, out var course))
                slots[SlotFiller.SlotTypes.CourseName] = course.Name;
        }
    }

    /// <summary>
    /// 重置对话
    /// </summary>
    public void Reset()
    {
        _history.Clear();
        _lastLinkedEntities.Clear();
        _state = DialogueState.Start;
    }
}

/// <summary>
/// 对话轮次记录
/// </summary>
public class DialogueTurn
{
    public string UserInput { get; set; } = string.Empty;
    public IntentType Intent { get; set; }
    public double Confidence { get; set; }
    public Dictionary<string, string> Slots { get; set; } = new();
    public Dictionary<string, GraphEntity> LinkedEntities { get; set; } = new();
    public Answer Answer { get; set; } = new();
}
