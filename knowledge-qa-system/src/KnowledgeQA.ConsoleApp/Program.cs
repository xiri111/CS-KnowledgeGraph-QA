using KnowledgeQA.Core.Dialogue;
using KnowledgeQA.Core.KnowledgeGraph;

namespace KnowledgeQA.ConsoleApp;

/// <summary>
/// 控制台交互模式 - 用于在非Windows环境下演示系统
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        // ===== 全局异常处理 =====
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[致命错误] {ex?.Message ?? "未知错误"}");
            Console.ResetColor();
        };

        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // 初始化知识图谱
            Console.WriteLine("正在加载知识图谱...");
            var graph = new KnowledgeGraphStore();

            var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataDir))
            {
                dataDir = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..", "..", "..", "..", "KnowledgeQA.Core", "Data"));
            }

            if (Directory.Exists(dataDir))
            {
                await graph.LoadFromDirectoryAsync(dataDir);
                Console.WriteLine($"✅ 知识图谱加载完成: {graph.EntityCount} 个实体, {graph.RelationCount} 条关系");
            }
            else
            {
                Console.WriteLine("⚠️ 未找到数据目录，使用空图谱");
            }

            // 初始化对话管理器
            var dialogue = new DialogueManager(graph);

            // 显示欢迎信息
            PrintWelcome();

            // 主交互循环
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n你: ");
                Console.ResetColor();

                var input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input)) continue;

                // 退出命令
                if (input is "exit" or "quit" or "退出" or "q")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("再见！👋");
                    Console.ResetColor();
                    break;
                }

                // 清屏
                if (input is "clear" or "cls")
                {
                    Console.Clear();
                    PrintWelcome();
                    continue;
                }

                // 处理输入
                try
                {
                    var answer = dialogue.ProcessInput(input);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("系统: ");
                    Console.ResetColor();

                    if (answer.Success)
                    {
                        Console.WriteLine(answer.Text);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(answer.Text);
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[错误] {ex.Message}");
                    Console.ResetColor();
                }
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"启动失败: {ex.Message}");
            Console.ResetColor();
            Environment.Exit(1);
        }
    }

    private static void PrintWelcome()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║   基于领域知识图谱的智能问答系统              ║");
        Console.WriteLine("║   领域: 大学课程知识                          ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("输入自然语言问题进行查询，例如：");
        Console.WriteLine("  · 数据结构是谁教的？");
        Console.WriteLine("  · 操作系统的先修课是什么？");
        Console.WriteLine("  · 张三老师还教什么课？");
        Console.WriteLine("  · 编译原理在哪个教室？");
        Console.WriteLine("  · 人工智能什么时候上课？");
        Console.WriteLine("  · 计算机学院有哪些课？");
        Console.WriteLine();
        Console.WriteLine("输入 'exit' 退出，'clear' 清屏");
    }
}
