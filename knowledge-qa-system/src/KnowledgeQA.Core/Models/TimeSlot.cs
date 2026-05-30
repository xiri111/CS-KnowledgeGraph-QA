namespace KnowledgeQA.Core.Models;

/// <summary>
/// 时间段实体
/// </summary>
public class TimeSlot : GraphEntity
{
    public TimeSlot() => Type = "TimeSlot";

    /// <summary>星期几 (1-7)</summary>
    public int DayOfWeek { get; set; }

    /// <summary>起始节次</summary>
    public int StartPeriod { get; set; }

    /// <summary>结束节次</summary>
    public int EndPeriod { get; set; }

    /// <summary>周次范围，如 "1-16"</summary>
    public string WeekRange { get; set; } = string.Empty;

    public override string ToString()
    {
        var dayNames = new[] { "", "周一", "周二", "周三", "周四", "周五", "周六", "周日" };
        return $"{dayNames[DayOfWeek]} 第{StartPeriod}-{EndPeriod}节 ({WeekRange}周)";
    }
}
