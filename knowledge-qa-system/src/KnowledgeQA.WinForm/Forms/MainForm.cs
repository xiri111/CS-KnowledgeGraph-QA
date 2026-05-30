using KnowledgeQA.Core.Dialogue;
using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.WinForm;

/// <summary>
/// 主窗体 - 智能问答界面
/// </summary>
public class MainForm : Form
{
    // ===== 控件 =====
    private readonly RichTextBox _chatDisplay;
    private readonly TextBox _inputBox;
    private readonly Button _sendButton;
    private readonly Button _clearButton;
    private readonly StatusStrip _statusStrip;
    private readonly ToolStripStatusLabel _statusLabel;
    private readonly Panel _inputPanel;
    private readonly Panel _headerPanel;
    private readonly Label _titleLabel;
    private readonly MenuStrip _menuStrip;

    // ===== 业务逻辑 =====
    private readonly DialogueManager _dialogue;
    private readonly KnowledgeGraphStore _graph;

    public MainForm()
    {
        _dialogue = Program.Dialogue ?? throw new InvalidOperationException("对话管理器未初始化");
        _graph = Program.Graph ?? throw new InvalidOperationException("知识图谱未初始化");

        // ===== 窗体设置 =====
        Text = "基于领域知识图谱的智能问答系统";
        Size = new Size(800, 600);
        MinimumSize = new Size(600, 400);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 245, 250);

        // ===== 菜单栏 =====
        _menuStrip = new MenuStrip { BackColor = Color.FromArgb(63, 81, 181) };

        var fileMenu = new ToolStripMenuItem("文件");
        fileMenu.DropDownItems.Add("打开图谱浏览器", null, (s, e) =>
        {
            try
            {
                var graphForm = new GraphViewForm(_graph);
                graphForm.Show(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开图谱浏览器失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        });
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("退出", null, (s, e) => Close());
        _menuStrip.Items.Add(fileMenu);

        var helpMenu = new ToolStripMenuItem("帮助");
        helpMenu.DropDownItems.Add("使用说明", null, (s, e) =>
        {
            var answer = _dialogue.ProcessInput("帮助");
            MessageBox.Show(answer.Text, "使用说明",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
        helpMenu.DropDownItems.Add("关于", null, (s, e) =>
        {
            MessageBox.Show(
                "基于领域知识图谱的智能问答系统\n\n" +
                "技术栈: C# / OOP / JSON / LINQ / 正则表达式\n" +
                "       异步编程 / 单元测试 / 异常处理\n\n" +
                "武汉大学 - 软件构造基础课程大作业",
                "关于",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
        _menuStrip.Items.Add(helpMenu);

        Controls.Add(_menuStrip);
        MainMenuStrip = _menuStrip;

        // ===== 顶部标题栏 =====
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(63, 81, 181),
            Padding = new Padding(20, 10, 20, 10)
        };

        _titleLabel = new Label
        {
            Text = "🎓 课程知识图谱问答系统",
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        _headerPanel.Controls.Add(_titleLabel);

        // ===== 聊天显示区域 =====
        _chatDisplay = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = new Font("微软雅黑", 11),
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            Margin = new Padding(10),
        };

        var chatPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15, 10, 15, 5),
            BackColor = Color.FromArgb(245, 245, 250)
        };
        chatPanel.Controls.Add(_chatDisplay);

        // ===== 底部输入区域 =====
        _inputPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = Color.White,
            Padding = new Padding(15, 10, 15, 10)
        };

        _inputBox = new TextBox
        {
            Location = new Point(15, 12),
            Size = new Size(530, 36),
            Font = new Font("微软雅黑", 11),
            PlaceholderText = "请输入您的问题，如：数据结构是谁教的？",
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
        };

        _sendButton = new Button
        {
            Text = "发送",
            Location = new Point(555, 10),
            Size = new Size(80, 38),
            BackColor = Color.FromArgb(63, 81, 181),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 10, FontStyle.Bold),
            Anchor = AnchorStyles.Right | AnchorStyles.Top
        };
        _sendButton.FlatAppearance.BorderSize = 0;

        _clearButton = new Button
        {
            Text = "清空",
            Location = new Point(645, 10),
            Size = new Size(80, 38),
            BackColor = Color.FromArgb(158, 158, 158),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 10),
            Anchor = AnchorStyles.Right | AnchorStyles.Top
        };
        _clearButton.FlatAppearance.BorderSize = 0;

        _inputPanel.Controls.AddRange(new Control[] { _inputBox, _sendButton, _clearButton });

        // ===== 状态栏 =====
        _statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(63, 81, 181),
        };

        _statusLabel = new ToolStripStatusLabel
        {
            Text = $"实体: {_graph.EntityCount} | 关系: {_graph.RelationCount} | 就绪",
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9),
        };

        _statusStrip.Items.Add(_statusLabel);

        // ===== 布局组装 =====
        Controls.Add(chatPanel);
        Controls.Add(_headerPanel);
        Controls.Add(_inputPanel);
        Controls.Add(_statusStrip);

        // ===== 事件绑定 =====
        _sendButton.Click += async (s, e) => await SendQuestionAsync();
        _clearButton.Click += (s, e) => ClearChat();
        _inputBox.KeyDown += async (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                await SendQuestionAsync();
        };

        // ===== 欢迎消息 =====
        ShowWelcomeMessage();
    }

    /// <summary>
    /// 显示欢迎消息
    /// </summary>
    private void ShowWelcomeMessage()
    {
        AppendSystemMessage("欢迎使用课程知识图谱问答系统！");
        AppendSystemMessage("您可以问我关于课程、教师、教室、上课时间等问题。");
        AppendSystemMessage("输入\"帮助\"查看支持的问答类型。\n");
    }

    /// <summary>
    /// 异步发送问题并获取回答
    /// </summary>
    private async Task SendQuestionAsync()
    {
        var input = _inputBox.Text.Trim();
        if (string.IsNullOrEmpty(input)) return;

        _inputBox.Clear();
        _sendButton.Enabled = false;
        _statusLabel.Text = "思考中...";

        try
        {
            // 显示用户消息
            AppendUserMessage(input);

            // 异步处理（使用Task.Run避免阻塞UI线程）
            var answer = await Task.Run(() => _dialogue.ProcessInput(input));

            // 显示系统回答
            AppendBotMessage(answer.Text, answer.Success);
        }
        catch (Exception ex)
        {
            // 异常处理：捕获并显示友好错误信息
            AppendBotMessage($"抱歉，处理您的问题时出现错误：{ex.Message}", false);
        }
        finally
        {
            _sendButton.Enabled = true;
            _statusLabel.Text = $"实体: {_graph.EntityCount} | 关系: {_graph.RelationCount} | 就绪";
            _inputBox.Focus();
        }
    }

    /// <summary>
    /// 清空聊天记录
    /// </summary>
    private void ClearChat()
    {
        _chatDisplay.Clear();
        _dialogue.Reset();
        ShowWelcomeMessage();
    }

    // ===== 消息显示方法 =====

    private void AppendUserMessage(string text)
    {
        _chatDisplay.SelectionStart = _chatDisplay.TextLength;
        _chatDisplay.SelectionLength = 0;
        _chatDisplay.SelectionColor = Color.FromArgb(63, 81, 181);
        _chatDisplay.SelectionFont = new Font("微软雅黑", 11, FontStyle.Bold);
        _chatDisplay.AppendText($"🙋 你: ");
        _chatDisplay.SelectionColor = Color.FromArgb(33, 33, 33);
        _chatDisplay.SelectionFont = new Font("微软雅黑", 11);
        _chatDisplay.AppendText($"{text}\n\n");
        _chatDisplay.ScrollToCaret();
    }

    private void AppendBotMessage(string text, bool success)
    {
        _chatDisplay.SelectionStart = _chatDisplay.TextLength;
        _chatDisplay.SelectionLength = 0;
        _chatDisplay.SelectionColor = success ? Color.FromArgb(76, 175, 80) : Color.FromArgb(244, 67, 54);
        _chatDisplay.SelectionFont = new Font("微软雅黑", 11, FontStyle.Bold);
        _chatDisplay.AppendText($"🤖 系统: ");
        _chatDisplay.SelectionColor = Color.FromArgb(66, 66, 66);
        _chatDisplay.SelectionFont = new Font("微软雅黑", 11);
        _chatDisplay.AppendText($"{text}\n\n");
        _chatDisplay.ScrollToCaret();
    }

    private void AppendSystemMessage(string text)
    {
        _chatDisplay.SelectionStart = _chatDisplay.TextLength;
        _chatDisplay.SelectionLength = 0;
        _chatDisplay.SelectionColor = Color.FromArgb(158, 158, 158);
        _chatDisplay.SelectionFont = new Font("微软雅黑", 9);
        _chatDisplay.AppendText($"  {text}\n");
        _chatDisplay.ScrollToCaret();
    }
}
