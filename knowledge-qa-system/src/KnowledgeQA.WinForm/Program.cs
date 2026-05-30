using KnowledgeQA.Core.Dialogue;
using KnowledgeQA.Core.KnowledgeGraph;

namespace KnowledgeQA.WinForm;

/// <summary>
/// 程序入口 - 包含全局异常处理
/// </summary>
internal static class Program
{
    /// <summary>
    /// 对话管理器全局实例
    /// </summary>
    internal static DialogueManager? Dialogue { get; private set; }

    /// <summary>
    /// 知识图谱全局实例
    /// </summary>
    internal static KnowledgeGraphStore? Graph { get; private set; }

    [STAThread]
    static void Main()
    {
        // ===== 全局异常处理 =====

        // UI线程未捕获异常
        Application.ThreadException += (sender, e) =>
        {
            ShowError($"UI异常: {e.Exception.Message}", e.Exception);
        };

        // 非UI线程未捕获异常
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            ShowError($"未处理异常: {ex?.Message ?? "未知错误"}", ex);
        };

        // Task未观察到的异常
        TaskScheduler.UnobservedTaskException += (sender, e) =>
        {
            ShowError($"异步任务异常: {e.Exception?.InnerException?.Message ?? "未知错误"}", e.Exception);
            e.SetObserved(); // 标记已观察，防止进程终止
        };

        ApplicationConfiguration.Initialize();

        try
        {
            // 初始化知识图谱
            Graph = new KnowledgeGraphStore();
            var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            // 如果Data目录不存在，尝试从项目目录查找
            if (!Directory.Exists(dataDir))
            {
                dataDir = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..", "..", "..", "..", "KnowledgeQA.Core", "Data"));
            }

            if (Directory.Exists(dataDir))
            {
                Graph.LoadFromDirectoryAsync(dataDir).GetAwaiter().GetResult();
            }

            // 初始化对话管理器
            Dialogue = new DialogueManager(Graph);

            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            ShowError($"启动失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 显示错误信息（全局异常处理）
    /// </summary>
    private static void ShowError(string message, Exception? ex)
    {
        var detail = ex?.ToString() ?? "";
        if (detail.Length > 500) detail = detail[..500] + "...";

        MessageBox.Show(
            $"{message}\n\n详细信息:\n{detail}",
            "错误",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
