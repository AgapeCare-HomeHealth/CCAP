namespace CCAP.Application.Features.Patients.DTOs;

public sealed class PatientWorkflowResponseDto
{
    public PatientHeaderResponseDto Header { get; set; } = new();

    public DateTime? ReferralDate { get; set; }
    public string ReferralNotes { get; set; } = "";
    public string InternalNotes { get; set; } = "";

    public List<WorkflowStageResponseDto> WorkflowStages { get; set; } = [];

    public NextActionResponseDto NextAction { get; set; } = new();

    public KeyInformationResponseDto KeyInformation { get; set; } = new();

    public List<ActivityResponseDto> RecentActivities { get; set; } = [];

    // Complete patient-history timeline. This is separate from PatientAuditLogs.
    public List<PatientTimelineEventResponseDto> TimelineEvents { get; set; } = [];

    public PatientSummaryResponseDto Summary { get; set; } = new();

    public List<ComplianceItemResponseDto> ComplianceItems { get; set; } = [];

    public WorkflowDetailsResponseDto WorkflowDetails { get; set; } = new();
}

public sealed class WorkflowDetailsResponseDto
{
    public List<RecertificationRecordResponseDto> RecertificationRecords { get; set; } = [];
    public DateOnly? PreAuthDueDate { get; set; }
    public int? NumberOfVisits { get; set; }
    public string CaseMixType { get; set; } = "";
    public string HospitalDcSummaryNotes { get; set; } = "";
    public string DmeMedSupplyNotes { get; set; } = "";
    public string SocFeedbackFromPatient { get; set; } = "";
    public string HighLevelOfCareSpecialNeeds { get; set; } = "";
    public DateOnly? TifDate { get; set; }
    public DateOnly? RocDate { get; set; }
    public DateOnly? RecertDate { get; set; }
    public bool? PcpPtNotified { get; set; }
    public DateOnly? DischargeDate { get; set; }
    public string DischargeFeedback { get; set; } = "";
    public string TransferDestination { get; set; } = "";
    public DateOnly? TransferDate { get; set; }
    public string TransferReason { get; set; } = "";
}

public sealed class PatientHeaderResponseDto
{
    public Guid PatientId { get; set; }

    public Guid ReferralId { get; set; }

    public string FirstName { get; set; } = "";

    public string MiddleName { get; set; } = "";

    public string LastName { get; set; } = "";

    public int Age { get; set; }

    public string MRN { get; set; } = "";

    public string ReferralNumber { get; set; } = "";

    public string Status { get; set; } = "";

    public DateOnly? SocDate { get; set; }

    public string Coordinator { get; set; } = "";
    public Guid? CoordinatorId { get; set; }
    public Guid? SecondaryCoordinatorId { get; set; }
    public Guid? BackupCoordinatorId { get; set; }
    public string SecondaryCoordinator { get; set; } = "";
    public string BackupCoordinator { get; set; } = "";
    public DateOnly? DateOfBirth { get; set; }
    public string Gender { get; set; } = "";
    public string PrimaryPhone { get; set; } = "";
    public string AlternatePhone { get; set; } = "";
    public string StreetAddress { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public string EmergencyContactName { get; set; } = "";
    public string EmergencyContactRelationship { get; set; } = "";
    public string EmergencyContactPhone { get; set; } = "";
    public string EmergencyContactsJson { get; set; } = "";
    public DateTime? ReferralDate { get; set; }
    public string ReferralType { get; set; } = "";
    public string ReferralSource { get; set; } = "";
    public string ReferralChannel { get; set; } = "";
    public string Priority { get; set; } = "";
    public string ReferringPhysician { get; set; } = "";
    public string PhysicianPhone { get; set; } = "";
    public string PhysicianFax { get; set; } = "";
    public string PhysicianNpi { get; set; } = "";
    public string PcosRegistered { get; set; } = "";
    public string PrimaryDiagnosis { get; set; } = "";
    public string SecondaryDiagnosis { get; set; } = "";
    public string ReferralNotes { get; set; } = "";
    public string VisitPriority { get; set; } = "";
    public string CaseStatus { get; set; } = "";
    public string InternalNotes { get; set; } = "";

    public string Branch { get; set; } = "";

    public int EpisodeNumber { get; set; }
}

public sealed class WorkflowStageResponseDto
{
    public int Sequence { get; set; }

    public string StageCode { get; set; } = "";

    public string StageName { get; set; } = "";

    public string Description { get; set; } = "";

    public int Status { get; set; }

    public DateTime? CompletedDate { get; set; }

    public Guid? AssignedUserId { get; set; }

    public string AssignedUserName { get; set; } = "";

    public bool IsClickable { get; set; }

    public int CompletedItemCount { get; set; }

    public int OutstandingItemCount { get; set; }

    public string Route { get; set; } = "";
}

public sealed class NextActionResponseDto
{
    public Guid TaskId { get; set; }

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    public DateTime DueDate { get; set; }

    public string PageRoute { get; set; } = "";

    public string Icon { get; set; } = "";

    public bool IsOverdue { get; set; }
}

public sealed class KeyInformationResponseDto
{
    public string Coordinator { get; set; } = "";
    public Guid? CoordinatorId { get; set; }
    public Guid? SecondaryCoordinatorId { get; set; }
    public Guid? BackupCoordinatorId { get; set; }
    public string SecondaryCoordinator { get; set; } = "";
    public string BackupCoordinator { get; set; } = "";

    public string Clinician { get; set; } = "";

    public string Discipline { get; set; } = "";

    public int Episode { get; set; }

    public string Branch { get; set; } = "";

    public string Payor { get; set; } = "";

    public string Priority { get; set; } = "";

    public string PrimaryCarePhysician { get; set; } = "";
    public string PhysicianFax { get; set; } = "";
    public string PhysicianNpi { get; set; } = "";
    public string PcosRegistered { get; set; } = "";
}


public sealed class PatientTimelineEventResponseDto
{
    public Guid EventId { get; set; }
    public DateTime EventDate { get; set; }
    public string EventType { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string PerformedBy { get; set; } = "System";
}

public sealed class ActivityResponseDto
{
    public Guid ActivityId { get; set; }

    public DateTime ActivityDate { get; set; }

    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    public string PerformedBy { get; set; } = "";

    public string ActivityType { get; set; } = "";
}

public sealed class PatientSummaryResponseDto
{
    public string PrimaryDiagnosis { get; set; } = "";

    public string SecondaryDiagnosis { get; set; } = "";

    public string Insurance { get; set; } = "";

    public string InsuranceMemberId { get; set; } = "";

    public DateOnly? AuthorizationDate { get; set; }

    public int? AuthorizedVisits { get; set; }

    public bool AuthorizationRequired { get; set; }

    public DateOnly? SocDate { get; set; }

    public string SocVisitStatus { get; set; } = "";

    public DateTime? SocScheduledAt { get; set; }

    public DateTime? SocCompletedAt { get; set; }

    public Guid? SocClinicianId { get; set; }

    public string SocClinician { get; set; } = "";

    public string Address { get; set; } = "";

    public string PhoneNumber { get; set; } = "";

    public bool InsuranceVerified { get; set; }

    public DateTime? InsuranceVerifiedAt { get; set; }

    public Guid? InsuranceVerifiedByUserId { get; set; }

    public string InsuranceVerifiedBy { get; set; } = "";
}

public sealed class ComplianceItemResponseDto
{
    public Guid ComplianceRecordId { get; set; }

    public string RequirementCode { get; set; } = "";

    public string RequirementName { get; set; } = "";

    public string Description { get; set; } = "";

    public bool IsCompleted { get; set; }

    public string? ComplianceStatus { get; set; }

    public DateTime? CompletedAt { get; set; }

    public Guid? CompletedByUserId { get; set; }

    public string CompletedByUserName { get; set; } = "";

    public int Phase { get; set; }
}


public sealed class RecertificationRecordResponseDto
{
    public Guid Id { get; set; }
    public DateOnly? ReceivedDate { get; set; }
    public string? PcpPtNotified { get; set; }
    public string OngoingCareCaseMixType { get; set; } = "";
    public DateOnly? OngoingCareTifDate { get; set; }
    public DateOnly? OngoingCareRocDate { get; set; }
    public List<RecertificationOngoingCareItemResponseDto> OngoingCareItems { get; set; } = [];
}

public sealed class RecertificationOngoingCareItemResponseDto
{
    public string RequirementCode { get; set; } = "";
    public string? Status { get; set; }
}
