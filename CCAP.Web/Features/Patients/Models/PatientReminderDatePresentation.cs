namespace CCAP.Web.Features.Patients.Models;

public static class PatientReminderDatePresentation
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public static string? GetUrgencyLabel(DateOnly dueDate, string status)
    {
        if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase)) return null;
        if (dueDate < Today) return "Overdue";
        if (dueDate == Today) return "Due today";

        var daysUntilDue = dueDate.DayNumber - Today.DayNumber;
        return daysUntilDue switch
        {
            1 => "Due tomorrow",
            <= 4 => $"Due in {daysUntilDue} days",
            _ => null
        };
    }

    public static string GetUrgencyClass(DateOnly dueDate) =>
        dueDate < Today ? "overdue" : dueDate == Today ? "due-today" : "coming-soon";
}
