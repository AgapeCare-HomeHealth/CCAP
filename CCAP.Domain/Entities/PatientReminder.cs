namespace CCAP.Domain.Entities;

public sealed class PatientReminder
{
    private PatientReminder() { }

    public Guid PatientReminderId { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid AssignedToUserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateOnly DueDate { get; private set; }
    public string Status { get; private set; } = Pending;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public Patient Patient { get; private set; } = null!;
    public ApplicationUser AssignedToUser { get; private set; } = null!;

    public const string Pending = "Pending";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string Deleted = "Deleted";

    public PatientReminder(Guid patientId, Guid assignedToUserId, string title, DateOnly dueDate)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Reminder title is required.", nameof(title));
        if (title.Trim().Length > 200) throw new ArgumentException("Reminder title cannot exceed 200 characters.", nameof(title));
        if (dueDate == default) throw new ArgumentException("Reminder date is required.", nameof(dueDate));

        PatientReminderId = Guid.NewGuid();
        PatientId = patientId;
        AssignedToUserId = assignedToUserId;
        Title = title.Trim();
        DueDate = dueDate;
        Status = Pending;
        CreatedAt = UpdatedAt = DateTime.UtcNow;
    }

    public void Complete() { EnsurePending(); Status = Completed; UpdatedAt = DateTime.UtcNow; }
    public void Cancel() { EnsurePending(); Status = Cancelled; UpdatedAt = DateTime.UtcNow; }
    public void Delete()
    {
        if (Status == Deleted) return;
        Status = Deleted;
        UpdatedAt = DateTime.UtcNow;
    }
    public void UpdateDetails(string title, DateOnly dueDate)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Reminder title is required.", nameof(title));
        if (title.Trim().Length > 200) throw new ArgumentException("Reminder title cannot exceed 200 characters.", nameof(title));
        if (dueDate == default) throw new ArgumentException("Reminder date is required.", nameof(dueDate));
        Title = title.Trim();
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Reopen()
    {
        if (Status != Completed) throw new InvalidOperationException("Only a completed reminder can be reopened.");
        Status = Pending;
        UpdatedAt = DateTime.UtcNow;
    }

    private void EnsurePending()
    {
        if (Status != Pending) throw new InvalidOperationException("Only a pending reminder can be changed.");
    }
}
