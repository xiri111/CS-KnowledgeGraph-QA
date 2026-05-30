using KnowledgeQA.Core.KnowledgeGraph;
using KnowledgeQA.Core.Models;

namespace KnowledgeQA.WinForm;

/// <summary>
/// 知识图谱浏览窗体 - 展示实体和关系
/// </summary>
public class GraphViewForm : Form
{
    private readonly KnowledgeGraphStore _graph;
    private readonly TreeView _treeView;
    private readonly ListView _detailView;

    public GraphViewForm(KnowledgeGraphStore graph)
    {
        _graph = graph;

        Text = "知识图谱浏览器";
        Size = new Size(900, 600);
        MinimumSize = new Size(700, 400);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;

        // ===== 左侧面板：实体树 =====
        var leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 250,
            BackColor = Color.White,
        };

        _treeView = new TreeView
        {
            Dock = DockStyle.Fill,
            Font = new Font("微软雅黑", 10),
            ShowLines = true,
            ShowPlusMinus = true,
            ShowRootLines = true,
        };
        _treeView.AfterSelect += OnTreeNodeSelected;
        leftPanel.Controls.Add(_treeView);

        // ===== 分隔线 =====
        var divider = new Panel
        {
            Dock = DockStyle.Left,
            Width = 2,
            BackColor = Color.FromArgb(220, 220, 220),
        };

        // ===== 右侧面板：详情 =====
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(8),
        };

        _detailView = new ListView
        {
            Dock = DockStyle.Fill,
            Font = new Font("微软雅黑", 10),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
        };
        _detailView.Columns.Add("属性", 120);
        _detailView.Columns.Add("值", 400);
        rightPanel.Controls.Add(_detailView);

        // 注意：Dock=Fill 的必须最后添加！
        Controls.Add(rightPanel);
        Controls.Add(divider);
        Controls.Add(leftPanel);

        // 加载数据
        LoadGraphData();
    }

    private void LoadGraphData()
    {
        _treeView.BeginUpdate();
        _treeView.Nodes.Clear();

        var groups = _graph.Entities
            .GroupBy(e => e.Type)
            .OrderBy(g => g.Key);

        var typeNames = new Dictionary<string, string>
        {
            ["Course"] = "课程",
            ["Teacher"] = "教师",
            ["Classroom"] = "教室",
            ["College"] = "学院",
            ["TimeSlot"] = "时间段",
        };

        foreach (var group in groups)
        {
            var displayName = typeNames.GetValueOrDefault(group.Key, group.Key);
            var parentNode = new TreeNode(displayName) { Tag = $"type:{group.Key}" };

            foreach (var entity in group.OrderBy(e => e.Name))
            {
                var node = new TreeNode(entity.Name) { Tag = entity };
                parentNode.Nodes.Add(node);
            }

            _treeView.Nodes.Add(parentNode);
        }

        _treeView.ExpandAll();
        _treeView.EndUpdate();
    }

    private void OnTreeNodeSelected(object? sender, TreeViewEventArgs e)
    {
        _detailView.BeginUpdate();
        _detailView.Items.Clear();

        if (e.Node?.Tag is GraphEntity entity)
        {
            AddDetailRow("ID", entity.Id);
            AddDetailRow("名称", entity.Name);
            AddDetailRow("类型", entity.Type);

            switch (entity)
            {
                case Course c:
                    AddDetailRow("课程号", c.CourseId);
                    AddDetailRow("学分", c.Credits.ToString());
                    AddDetailRow("学时", c.Hours.ToString());
                    AddDetailRow("简介", c.Description);
                    break;
                case Teacher t:
                    AddDetailRow("职称", t.Title);
                    AddDetailRow("邮箱", t.Email);
                    AddDetailRow("办公室", t.Office);
                    break;
                case Classroom cr:
                    AddDetailRow("容量", cr.Capacity.ToString());
                    AddDetailRow("类型", cr.RoomType);
                    break;
                case College col:
                    AddDetailRow("地址", col.Address);
                    AddDetailRow("电话", col.Phone);
                    break;
                case TimeSlot ts:
                    AddDetailRow("星期", ts.DayOfWeek.ToString());
                    AddDetailRow("节次", $"{ts.StartPeriod}-{ts.EndPeriod}");
                    AddDetailRow("周次", ts.WeekRange);
                    break;
            }

            var relations = _graph.Relations
                .Where(r => r.SourceId == entity.Id || r.TargetId == entity.Id)
                .ToList();

            if (relations.Any())
            {
                AddDetailRow("", "");
                AddDetailRow("-- 关联关系 --", $"共 {relations.Count} 条");

                foreach (var rel in relations)
                {
                    var otherId = rel.SourceId == entity.Id ? rel.TargetId : rel.SourceId;
                    var other = _graph.GetEntity(otherId);
                    var direction = rel.SourceId == entity.Id ? "->" : "<-";
                    AddDetailRow(rel.RelationType, $"{direction} {other?.Name ?? otherId}");
                }
            }
        }

        _detailView.EndUpdate();
    }

    private void AddDetailRow(string key, string value)
    {
        var item = new ListViewItem(key);
        item.SubItems.Add(value);
        _detailView.Items.Add(item);
    }
}
