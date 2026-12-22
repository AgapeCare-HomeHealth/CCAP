
namespace CCAP.Web.Features.Tracker.PatientWorkflow.Models;

public class PatientWorkflowDto
{
    public PatientHeaderDto Header { get; set; } = new();

    public DateTime? ReferralDate { get; set; }
    public string ReferralNotes { get; set; } = string.Empty;
    public string InternalNotes { get; set; } = string.Empty;

    public List<WorkflowStageDto> WorkflowStages { get; set; } = new();

    public NextActionDto NextAction { get; set; } = new();

    public KeyInformationDto KeyInformation { get; set; } = new();

    public List<ActivityDto> RecentActivities { get; set; } = new();
    public List<PatientTimelineEventDto> TimelineEvents { get; set; } = new();

    public PatientSummaryDto Summary { get; set; } = new();

    public List<ComplianceItemDto> ComplianceItems { get; set; } = new();
    public WorkflowDetailsDto WorkflowDetails { get; set; } = new();

    // =============================================================
    // SOC
    // =============================================================

    public string SocVisitStatus { get; set; } = "Not Scheduled";

    public DateTime? SocScheduledAt { get; set; }

    public DateTime? SocCompletedAt { get; set; }

    public Guid? SocClinicianId { get; set; }

    public string SocClinician { get; set; } = string.Empty;
}
public sealed class PatientTimelineEventDto
{
    public Guid EventId { get; set; }
    public DateTime EventDate { get; set; }
    public string EventType { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string PerformedBy { get; set; } = "System";
}

public class WorkflowDetailsDto { public List<RecertificationRecordDto> RecertificationRecords { get; set; } = new(); public string Section {get;set;}="All"; public DateOnly? PreAuthDueDate {get;set;} public int? NumberOfVisits {get;set;} public string CaseMixType{get;set;}=""; public string HospitalDcSummaryNotes{get;set;}=""; public string DmeMedSupplyNotes{get;set;}=""; public string SocFeedbackFromPatient{get;set;}=""; public string HighLevelOfCareSpecialNeeds{get;set;}=""; public DateOnly? TifDate{get;set;} public DateOnly? RocDate{get;set;} public DateOnly? RecertDate{get;set;} public bool? PcpPtNotified{get;set;} public DateOnly? DischargeDate{get;set;} public string DischargeFeedback{get;set;}=""; public string TransferDestination{get;set;}=""; public DateOnly? TransferDate{get;set;} public string TransferReason{get;set;}=""; }

public sealed class RecertificationRecordDto
{
    public Guid Id { get; set; }
    public DateOnly? ReceivedDate { get; set; }
    public string? PcpPtNotified { get; set; }
    public string OngoingCareCaseMixType { get; set; } = "";
    public DateOnly? OngoingCareTifDate { get; set; }
    public DateOnly? OngoingCareRocDate { get; set; }
    public List<RecertificationOngoingCareItemDto> OngoingCareItems { get; set; } = [];
}

public sealed class RecertificationOngoingCareItemDto
{
    public string RequirementCode { get; set; } = "";
    public string? Status { get; set; }
}
