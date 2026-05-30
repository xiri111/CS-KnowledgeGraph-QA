from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE

# 创建演示文稿
prs = Presentation()
prs.slide_width = Inches(13.333)
prs.slide_height = Inches(7.5)

# 配色方案
PRIMARY = RGBColor(63, 81, 181)    # 靛蓝
ACCENT = RGBColor(76, 175, 80)     # 绿色
DARK = RGBColor(33, 33, 33)        # 深灰
WHITE = RGBColor(255, 255, 255)
LIGHT_GRAY = RGBColor(245, 245, 250)
MED_GRAY = RGBColor(120, 120, 120)

def add_title_slide(title, subtitle):
    slide_layout = prs.slide_layouts[6]  # 空白
    slide = prs.slides.add_slide(slide_layout)

    # 背景色块
    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), prs.slide_width, prs.slide_height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = PRIMARY
    shape.line.fill.background()

    # 标题
    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(2.5), Inches(12.333), Inches(1.5))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = title
    p.font.size = Pt(44)
    p.font.bold = True
    p.font.color.rgb = WHITE
    p.alignment = PP_ALIGN.CENTER

    # 副标题
    sub_box = slide.shapes.add_textbox(Inches(0.5), Inches(4.2), Inches(12.333), Inches(1))
    tf = sub_box.text_frame
    p = tf.paragraphs[0]
    p.text = subtitle
    p.font.size = Pt(24)
    p.font.color.rgb = RGBColor(200, 200, 255)
    p.alignment = PP_ALIGN.CENTER

    # 底部信息
    info_box = slide.shapes.add_textbox(Inches(0.5), Inches(6.5), Inches(12.333), Inches(0.6))
    tf = info_box.text_frame
    p = tf.paragraphs[0]
    p.text = "软件构造基础 · 课程大作业汇报"
    p.font.size = Pt(16)
    p.font.color.rgb = RGBColor(180, 180, 220)
    p.alignment = PP_ALIGN.CENTER

    return slide

def add_section_slide(title):
    slide_layout = prs.slide_layouts[6]
    slide = prs.slides.add_slide(slide_layout)

    # 左侧色块
    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), Inches(4.5), prs.slide_height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = PRIMARY
    shape.line.fill.background()

    # 标题
    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(3), Inches(3.5), Inches(1.5))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = title
    p.font.size = Pt(36)
    p.font.bold = True
    p.font.color.rgb = WHITE
    p.alignment = PP_ALIGN.LEFT

    return slide

def add_content_slide(title, bullets, extra_text=""):
    slide_layout = prs.slide_layouts[6]
    slide = prs.slides.add_slide(slide_layout)

    # 顶部标题栏
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), prs.slide_width, Inches(1.1))
    bar.fill.solid()
    bar.fill.fore_color.rgb = PRIMARY
    bar.line.fill.background()

    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(0.25), Inches(12.333), Inches(0.7))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = title
    p.font.size = Pt(28)
    p.font.bold = True
    p.font.color.rgb = WHITE

    # 内容区域
    content_box = slide.shapes.add_textbox(Inches(0.6), Inches(1.4), Inches(12.133), Inches(5.8))
    tf = content_box.text_frame
    tf.word_wrap = True

    for i, bullet in enumerate(bullets):
        if i == 0:
            p = tf.paragraphs[0]
        else:
            p = tf.add_paragraph()
        p.text = f"●  {bullet}"
        p.font.size = Pt(20)
        p.font.color.rgb = DARK
        p.space_before = Pt(14)
        p.space_after = Pt(6)
        p.level = 0

    if extra_text:
        p = tf.add_paragraph()
        p.text = extra_text
        p.font.size = Pt(16)
        p.font.color.rgb = MED_GRAY
        p.space_before = Pt(20)
        p.font.italic = True

    return slide

def add_two_column_slide(title, left_title, left_items, right_title, right_items):
    slide_layout = prs.slide_layouts[6]
    slide = prs.slides.add_slide(slide_layout)

    # 顶部标题栏
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), prs.slide_width, Inches(1.1))
    bar.fill.solid()
    bar.fill.fore_color.rgb = PRIMARY
    bar.line.fill.background()

    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(0.25), Inches(12.333), Inches(0.7))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = title
    p.font.size = Pt(28)
    p.font.bold = True
    p.font.color.rgb = WHITE

    # 左栏标题
    lt = slide.shapes.add_textbox(Inches(0.6), Inches(1.3), Inches(5.8), Inches(0.5))
    tf = lt.text_frame
    p = tf.paragraphs[0]
    p.text = left_title
    p.font.size = Pt(22)
    p.font.bold = True
    p.font.color.rgb = PRIMARY

    # 左栏内容
    lc = slide.shapes.add_textbox(Inches(0.6), Inches(1.9), Inches(5.8), Inches(5.2))
    tf = lc.text_frame
    tf.word_wrap = True
    for i, item in enumerate(left_items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.text = f"• {item}"
        p.font.size = Pt(18)
        p.font.color.rgb = DARK
        p.space_before = Pt(10)
        p.space_after = Pt(4)

    # 分隔线
    line = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(6.6), Inches(1.3), Inches(0.02), Inches(5.5))
    line.fill.solid()
    line.fill.fore_color.rgb = RGBColor(200, 200, 220)
    line.line.fill.background()

    # 右栏标题
    rt = slide.shapes.add_textbox(Inches(6.8), Inches(1.3), Inches(5.8), Inches(0.5))
    tf = rt.text_frame
    p = tf.paragraphs[0]
    p.text = right_title
    p.font.size = Pt(22)
    p.font.bold = True
    p.font.color.rgb = PRIMARY

    # 右栏内容
    rc = slide.shapes.add_textbox(Inches(6.8), Inches(1.9), Inches(5.8), Inches(5.2))
    tf = rc.text_frame
    tf.word_wrap = True
    for i, item in enumerate(right_items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.text = f"• {item}"
        p.font.size = Pt(18)
        p.font.color.rgb = DARK
        p.space_before = Pt(10)
        p.space_after = Pt(4)

    return slide

def add_table_slide(title, headers, rows):
    slide_layout = prs.slide_layouts[6]
    slide = prs.slides.add_slide(slide_layout)

    # 顶部标题栏
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), prs.slide_width, Inches(1.1))
    bar.fill.solid()
    bar.fill.fore_color.rgb = PRIMARY
    bar.line.fill.background()

    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(0.25), Inches(12.333), Inches(0.7))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = title
    p.font.size = Pt(28)
    p.font.bold = True
    p.font.color.rgb = WHITE

    # 表格
    num_rows = len(rows) + 1
    num_cols = len(headers)
    table = slide.shapes.add_table(num_rows, num_cols, Inches(0.6), Inches(1.4), Inches(12.133), Inches(0.8 * num_rows)).table

    for i, header in enumerate(headers):
        cell = table.cell(0, i)
        cell.text = header
        cell.text_frame.paragraphs[0].font.size = Pt(16)
        cell.text_frame.paragraphs[0].font.bold = True
        cell.text_frame.paragraphs[0].font.color.rgb = WHITE
        cell.fill.solid()
        cell.fill.fore_color.rgb = PRIMARY

    for r_idx, row in enumerate(rows):
        for c_idx, text in enumerate(row):
            cell = table.cell(r_idx + 1, c_idx)
            cell.text = str(text)
            cell.text_frame.paragraphs[0].font.size = Pt(14)
            cell.text_frame.paragraphs[0].font.color.rgb = DARK
            if r_idx % 2 == 0:
                cell.fill.solid()
                cell.fill.fore_color.rgb = RGBColor(240, 240, 250)

    return slide

def add_end_slide():
    slide_layout = prs.slide_layouts[6]
    slide = prs.slides.add_slide(slide_layout)

    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), prs.slide_width, prs.slide_height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = PRIMARY
    shape.line.fill.background()

    title_box = slide.shapes.add_textbox(Inches(0.5), Inches(2.8), Inches(12.333), Inches(1.2))
    tf = title_box.text_frame
    p = tf.paragraphs[0]
    p.text = "感谢聆听"
    p.font.size = Pt(48)
    p.font.bold = True
    p.font.color.rgb = WHITE
    p.alignment = PP_ALIGN.CENTER

    sub_box = slide.shapes.add_textbox(Inches(0.5), Inches(4.2), Inches(12.333), Inches(1))
    tf = sub_box.text_frame
    p = tf.paragraphs[0]
    p.text = "欢迎批评指正"
    p.font.size = Pt(24)
    p.font.color.rgb = RGBColor(200, 200, 255)
    p.alignment = PP_ALIGN.CENTER

    return slide

# ========== 生成各页 ==========

# 第1页：封面
add_title_slide(
    "基于领域知识图谱的智能问答系统",
    "C# / .NET 8 · 大学课程知识域 · KBQA"
)

# 第2页：目录
add_content_slide("汇报提纲", [
    "项目背景与意义",
    "系统总体架构",
    "知识图谱构建",
    "问答系统实现",
    "技术亮点与课程对照",
    "系统演示与总结展望"
])

# 第3页：项目背景与意义
add_content_slide("项目背景与意义", [
    "知识图谱是语义网络的核心载体，广泛应用于智能问答、推荐系统等领域",
    "基于知识图谱的问答系统（KBQA）能够直接返回精准答案，优于传统搜索引擎",
    "选择大学课程知识域：贴近学生生活，数据易构造，答案易验证",
    "技术栈：C# / .NET 8，全面运用 OOP、JSON、LINQ、正则、异步、异常处理、单元测试",
    "支持自然语言提问与多轮对话，例如：\"数据结构是谁教的？\" \"他还教什么课？\""
])

# 第4页：系统总体架构
add_two_column_slide(
    "系统总体架构",
    "图谱创建模块",
    [
        "数据收集：JSON格式持久化存储",
        "Schema定义：5类实体 + 5种关系",
        "知识抽取：规则匹配 + 正则解析",
        "知识存储：内存邻接表 + 倒排索引"
    ],
    "问答系统模块",
    [
        "语言理解：意图识别、槽位填充、实体链接",
        "对话管理：多轮状态维护、指代消解",
        "知识计算：LINQ图查询、多跳推理",
        "交互界面：WinForm + Console 双模式"
    ]
)

# 第5页：知识图谱构建 —— Schema与数据
add_table_slide(
    "知识图谱构建 —— Schema 与数据",
    ["实体类型", "数量", "示例", "关键属性"],
    [
        ["Course（课程）", "10", "数据结构、操作系统", "学分、学时、课程号、简介"],
        ["Teacher（教师）", "5", "张三、李四", "职称、邮箱、办公室"],
        ["Classroom（教室）", "5", "教1-101", "容量、类型（多媒体/普通）"],
        ["College（学院）", "2", "计算机学院", "地址、电话"],
        ["TimeSlot（时间段）", "8", "周一3-4节", "星期、节次、周次"]
    ]
)

# 第6页：知识图谱构建 —— 存储与索引
add_content_slide("知识图谱构建 —— 存储与索引", [
    "核心类 KnowledgeGraphStore：采用邻接表结构存储图，实体字典索引 + 关系列表维护",
    "名称索引：Dictionary<string, List<GraphEntity>>，支持精确匹配与模糊查找",
    "倒排索引 InvertedIndex：关键词 → 实体ID集合映射，支持基于关键词的快速检索",
    "多跳推理 MultiHopQuery：从起始实体出发，沿指定关系类型进行N步遍历",
    "数据异步加载：JsonDataLoader 使用 Task.WhenAll 并行加载5类JSON文件，提升启动速度"
], "存储方案对应架构图中的知识存储层，倒排索引对应问题检索中的文本倒排索引")

# 第7页：问答系统 —— 语言理解
add_content_slide("问答系统 —— 语言理解（NLU）", [
    "意图识别 IntentRecognizer：基于正则表达式的规则匹配，定义9种意图类别",
    "规则带有优先级权重，通过匹配长度/输入长度 × 优先级计算置信度",
    "槽位填充 SlotFiller：提取关键信息，如《》包裹的课程名、中文教师姓名匹配",
    "实体链接 EntityLinker：将文本槽位映射到知识图谱中的具体实体节点",
    "支持精确匹配、模糊匹配（Contains）和倒排索引检索三种链接策略"
], "语言理解模块对应架构图中的意图识别、槽位填充、命名实体识别NER和实体链接")

# 第8页：问答系统 —— 对话管理与指代消解
add_content_slide("问答系统 —— 对话管理与指代消解", [
    "DialogueManager 采用组合模式，聚合 NLU、EntityLinker、AnswerGenerator 三个组件",
    "维护对话历史 DialogueTurn 记录每轮的输入、意图、槽位、实体和答案",
    "指代消解：识别代词（他/她/它/他的/她的/它的），自动继承上一轮实体到当前轮",
    "跨轮次类型推断：上一轮查课程教师，下一轮问\"它的先修课\"，可正确继承课程实体",
    "全局异常捕获：对话流程包裹 try-catch，确保系统不会因单条输入而崩溃"
])

# 第9页：问答系统 —— 知识计算与答案生成
add_content_slide("问答系统 —— 知识计算与答案生成", [
    "单跳查询：通过 LINQ 的 Where / Select / SelectMany 直接从关系列表筛选答案",
    "多跳推理：沿关系链遍历，支持查询间接先修课等需要多步推理的问题",
    "邻居查询 GetNeighbors：获取与某实体通过关系直接连接的所有实体（含出边和入边）",
    "答案生成 AnswerGenerator：根据意图类型和查询结果，采用模板化方式生成自然语言",
    "WinForm异步处理：Task.Run 避免阻塞UI线程，状态栏实时显示图谱统计信息"
])

# 第10页：技术亮点与课程要求对照
add_table_slide(
    "技术亮点与课程要求对照",
    ["课程要求", "实现位置", "技术说明"],
    [
        ["OOP", "Models/ 继承体系", "GraphEntity 抽象基类 → 5种实体子类；组合优于继承"],
        ["JSON", "JsonDataLoader", "System.Text.Json 异步序列化/反序列化"],
        ["LINQ", "KnowledgeGraphStore", "Where/Select/SelectMany/Distinct/FirstOrDefault"],
        ["正则表达式", "IntentRecognizer / SlotFiller", "意图匹配、槽位提取、中文姓名识别、分词"],
        ["异步编程", "JsonDataLoader / MainForm", "Task.WhenAll 并行加载；Task.Run 避免UI阻塞"],
        ["异常处理", "Program.cs / DialogueManager", "全局异常捕获 + 友好错误提示"],
        ["单元测试", "KnowledgeQA.Tests", "xUnit 32个用例，覆盖图谱/NLU/对话三大模块"]
    ]
)

# 第11页：系统界面与演示效果
add_content_slide("系统界面与演示效果", [
    "WinForm桌面应用：Material Design风格，包含聊天区、输入框、菜单栏和状态栏",
    "图谱浏览器 GraphViewForm：可视化查看实体节点和关系边，支持菜单栏一键打开",
    "Console控制台应用：轻量级命令行交互，适合快速测试和调试",
    "示例对话验证：\"数据结构是谁教的\" → 张三；\"他还教什么课\" → 通过指代消解返回多门课程",
    "\"操作系统的先修课是什么\" → 通过多跳查询返回《数据结构》《计算机组成原理》"
])

# 第12页：总结与展望
add_content_slide("总结与展望", [
    "成功构建了基于领域知识图谱的智能问答系统，涵盖图谱构建、NLU、对话管理和知识计算",
    "全面实践了 C# 核心特性：OOP、JSON、LINQ、正则、异步、异常处理、单元测试",
    "通过32个xUnit单元测试验证核心逻辑，WinForm+Console双界面满足不同场景",
    "展望1：引入BERT/DeepKE-LLM等深度学习模型，提升开放域实体识别与抽取能力",
    "展望2：迁移至Neo4j图数据库，支持更大规模数据；引入Faiss向量索引实现语义检索"
])

# 第13页：结束页
add_end_slide()

# 保存
prs.save("基于领域知识图谱的智能问答系统_汇报.pptx")
print("PPT 已生成：基于领域知识图谱的智能问答系统_汇报.pptx")
