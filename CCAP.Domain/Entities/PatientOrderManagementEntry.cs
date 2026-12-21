namespace CCAP.Domain.Entities;

public sealed class PatientOrderManagementEntry
{
    private PatientOrderManagementEntry() { }

    public Guid PatientOrderManagementEntryId { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public string PatientName { get; private set; } = string.Empty;
    public string ActivityType { get; private set; } = string.Empty;
    public DateOnly OrderDate { get; private set; }
    public string Label { get; private set; } = string.Empty;
    public DateOnly DueDate { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public PatientOrderManagementEntry(
        Guid patientId,
        Guid createdByUserId,
        string patientName,
        string activityType,
        DateOnly orderDate,
        string label,
        DateOnly dueDate,
        string status)
    {
        PatientOrderManagementEntryId = Guid.NewGuid();
        PatientId = patientId;
        CreatedByUserId = createdByUserId;
        CreatedAt = DateTime.UtcNow;
        Update(patientName, activityType, orderDate, label, dueDate, status);
    }

    public void Update(
        string patientName,
        string activityType,
        DateOnly orderDate,
        string label,
        DateOnly dueDate,
        string status)
    {
        PatientName = patientName.Trim();
        ActivityType = activityType.Trim();
        OrderDate = orderDate;
        Label = label.Trim();
        DueDate = dueDate;
        Status = status.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}

public static class PatientOrderManagementOptions
{
    public static IReadOnlyList<string> Labels { get; } =
        ["CRITICAL", "CRITICAL SUBSEQUENT", "MID CRITICAL", "NON CRITICAL"];

    public static IReadOnlyList<string> Statuses { get; } =
        ["FAXED", "SIGNED", "FAX 1X", "REFAX 2X", "REFAX 3X", "FOR LIAISE"];
}
