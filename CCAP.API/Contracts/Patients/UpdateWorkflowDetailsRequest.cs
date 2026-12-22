namespace CCAP.API.Contracts.Patients;
public sealed class UpdateWorkflowDetailsRequest
{ public List<RecertificationRecordRequest>? RecertificationRecords { get; set; } public string Section { get; set; } = "All"; public DateOnly? PreAuthDueDate{get;set;} public int? NumberOfVisits{get;set;} public string? CaseMixType{get;set;} public string? HospitalDcSummaryNotes{get;set;} public string? DmeMedSupplyNotes{get;set;} public string? SocFeedbackFromPatient{get;set;} public string? HighLevelOfCareSpecialNeeds{get;set;} public DateOnly? TifDate{get;set;} public DateOnly? RocDate{get;set;} public DateOnly? RecertDate{get;set;} public bool? PcpPtNotified{get;set;} public DateOnly? DischargeDate{get;set;} public string? DischargeFeedback{get;set;} public string? TransferDestination{get;set;} public DateOnly? TransferDate{get;set;} public string? TransferReason{get;set;} }

public sealed class RecertificationRecordRequest
{
    public Guid Id { get; set; }
    public DateOnly? ReceivedDate { get; set; }
    public string? PcpPtNotified { get; set; }
    public string? OngoingCareCaseMixType { get; set; }
    public DateOnly? OngoingCareTifDate { get; set; }
    public DateOnly? OngoingCareRocDate { get; set; }
    public List<RecertificationOngoingCareItemRequest>? OngoingCareItems { get; set; }
}

public sealed class RecertificationOngoingCareItemRequest
{
    public string RequirementCode { get; set; } = "";
    public string? Status { get; set; }
}
