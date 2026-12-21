namespace CCAP.Web.Features.Dashboard.Models;

public sealed class PatientReminderModel
{
    public Guid PatientReminderId { get; set; }
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string AssignedTo { get; set; } = string.Empty;
    public Guid AssignedToUserId { get; set; }
}
