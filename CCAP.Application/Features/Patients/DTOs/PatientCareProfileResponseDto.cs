namespace CCAP.Application.Features.Patients.DTOs;

public sealed class PatientCareProfileResponseDto
{
    public Guid PatientId { get; set; }

    public FaxInformationResponseDto Fax { get; set; } = new();

    public List<PatientNotificationResponseDto> Notifications { get; set; } = [];

    public List<PatientNoteResponseDto> Notes { get; set; } = [];

    public List<PatientServiceOrderResponseDto> ServiceOrders { get; set; } = [];

    public List<VisitResponseDto> UpcomingVisits { get; set; } = [];

    public List<PatientTaskResponseDto> Tasks { get; set; } = [];
    public List<PatientCareLogResponseDto> CareLogs { get; set; } = [];
    public List<PatientOrderManagementEntryResponseDto> OrderManagementEntries { get; set; } = [];

    // All other note-bearing patient records (calendar, assessment, and patient-level notes).
    public List<PatientRelatedNoteResponseDto> RelatedNotes { get; set; } = [];
}


// ============================================================
// FAX
// ============================================================

public sealed class FaxInformationResponseDto
{
    public Guid FaxId { get; set; }

    public Guid PatientId { get; set; }

    public string FaxNumber { get; set; } = string.Empty;

    public string ReferringProvider { get; set; } = string.Empty;

    public string Organization { get; set; } = string.Empty;

    public string DocumentType { get; set; } = string.Empty;

    public DateTime? ReceivedAt { get; set; }

    public bool Verified { get; set; }

    public string? Notes { get; set; }
}


// ============================================================
// NOTIFICATIONS
// ============================================================
//
// No notification entity is currently available in the
// patient-care domain, so this DTO remains available for
// future implementation. Do not populate it with fake data.
//

public sealed class PatientNotificationResponseDto
{
    public Guid NotificationId { get; set; }

    public Guid PatientId { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsRead { get; set; }
}


// ============================================================
// CALL NOTES
// ============================================================
//
// PatientNote in the Web UI is mapped from the real CallNote
// entity. We do NOT create fake patient notes.
//

public sealed class PatientNoteResponseDto
{
    public Guid NoteId { get; set; }

    public Guid PatientId { get; set; }

    public string ContactType { get; set; } = string.Empty;

    public string Method { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Priority { get; set; } = "Normal";

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool Resolved { get; set; }

    public string? Outcome { get; set; }
}


// ============================================================
// PATIENT SERVICE ORDERS
// ============================================================

public sealed class PatientServiceOrderResponseDto
{
    public Guid PatientServiceOrderId { get; set; }

    public Guid PatientId { get; set; }

    public Guid ServiceTypeId { get; set; }

    public string ServiceCode { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Frequency { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public bool IsPrimaryDiscipline { get; set; }
    public DateTime OrderDate { get; set; }
}


// ============================================================
// VISITS
// ============================================================

public sealed class VisitResponseDto
{
    public Guid VisitId { get; set; }

    public Guid PatientId { get; set; }

    public DateTime ScheduledDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public string AssignedTo { get; set; } = string.Empty;

    public string? Notes { get; set; }
}


// ============================================================
// PATIENT TASKS
// ============================================================

public sealed class PatientTaskResponseDto
{
    public Guid TaskId { get; set; }

    public Guid PatientId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public string AssignedTo { get; set; } = string.Empty;

    public string? PageRoute { get; set; }

    public bool IsOverdue { get; set; }
}
public sealed class PatientCareLogResponseDto { public Guid PatientCareLogId {get;set;} public string LogType {get;set;}=""; public string Item {get;set;}=""; public decimal? Quantity {get;set;} public string? Unit {get;set;} public DateTime RecordedAt {get;set;} public string? Notes {get;set;} public string? Status {get;set;} public string RecordedBy {get;set;}="System"; }

public sealed class PatientOrderManagementEntryResponseDto
{
    public Guid PatientOrderManagementEntryId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}


public sealed class PatientRelatedNoteResponseDto
{
    public string Source { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
}
