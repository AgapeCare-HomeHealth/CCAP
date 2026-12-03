using CCAP.Domain.Enums;

namespace CCAP.Domain.Entities;

public sealed class Referral
{
    private Referral()
    {
    }

    public Guid ReferralId { get; private set; }

    public string ReferralNumber { get; private set; }
        = string.Empty;

    public Guid? PatientId { get; private set; }

    public DateTime ReferralDate { get; private set; }

    public ReferralStatus Status { get; private set; }

    public string? Source { get; private set; }

    public string? ReferralType { get; private set; }

    public string? ReferralChannel { get; private set; }

    public string? Priority { get; private set; }

    public Guid? AssignedUserId { get; private set; }

    public DateTime? AssignedAt { get; private set; }

    public Guid LocationId { get; private set; }

    public Guid? DisciplineId { get; private set; }

    public string? VisitPriority { get; private set; }

    public string? CaseStatus { get; private set; }

    public string? PrimaryInsurance { get; private set; }

    public string? InsuranceMemberId { get; private set; }

    public DateOnly? AuthorizationDate { get; private set; }

    public int? ApprovedVisits { get; private set; }

    public bool AuthorizationRequired { get; private set; }

    public string? ReferringPhysician { get; private set; }

    public string? PhysicianPhone { get; private set; }

    public string? PhysicianFax { get; private set; }

    public string? PhysicianNpi { get; private set; }

    public string? PcosRegistered { get; private set; }

    public string? SecondaryDiagnosis { get; private set; }

    public string? ReferralNotes { get; private set; }

    public string? InternalNotes { get; private set; }

    // Referral Tracker fields are kept separate from clinical intake workflow fields.
    public string? PostedOn { get; private set; }
    public string? TrackerCoordinatorName { get; private set; }
    public string? TrackerStatus { get; private set; }
    public DateOnly? EstimatedDischargeDate { get; private set; }
    public string? FirstMarketingCall { get; private set; }
    public string? SecondCoordinatorCall { get; private set; }
    public string? ThirdCoordinatorCall { get; private set; }
    public string? Resolution { get; private set; }


    public Patient? Patient { get; private set; }

    public ApplicationUser? AssignedUser { get; private set; }

    public Location Location { get; private set; } = null!;

    public Discipline? Discipline { get; private set; }

    public ICollection<ReferralDocument> Documents { get; private set; }
        = new List<ReferralDocument>();

    public Referral(
        string referralNumber,
        DateTime referralDate,
        string? source,
        string? referralType,
        string? referralChannel,
        string? priority,
        Guid locationId,
        Guid? disciplineId,
        string? visitPriority,
        string? caseStatus,
        string? primaryInsurance,
        string? insuranceMemberId,
        DateOnly? authorizationDate,
        int? approvedVisits,
        bool authorizationRequired,
        string? referringPhysician,
        string? physicianPhone,
        string? physicianFax,
        string? physicianNpi,
        string? pcosRegistered,
        string? secondaryDiagnosis,
        string? referralNotes,
        string? internalNotes)
    {
        if (string.IsNullOrWhiteSpace(referralNumber))
            throw new ArgumentException(
                "Referral number is required.",
                nameof(referralNumber));

        if (locationId == Guid.Empty)
            throw new ArgumentException(
                "Location is required.",
                nameof(locationId));

        ReferralId = Guid.NewGuid();

        ReferralNumber =
            referralNumber.Trim();

        ReferralDate =
            referralDate;

        Source =
            Normalize(source);

        ReferralType =
            Normalize(referralType);

        ReferralChannel =
            Normalize(referralChannel);

        Priority =
            Normalize(priority);

        LocationId =
            locationId;

        DisciplineId =
            disciplineId;

        VisitPriority =
            Normalize(visitPriority);

        CaseStatus =
            Normalize(caseStatus);

        PrimaryInsurance =
            Normalize(primaryInsurance);

        InsuranceMemberId =
            Normalize(insuranceMemberId);

        AuthorizationDate =
            authorizationDate;

        ApprovedVisits =
            approvedVisits;

        AuthorizationRequired =
            authorizationRequired;

        ReferringPhysician =
            Normalize(referringPhysician);

        PhysicianPhone =
            Normalize(physicianPhone);

        PhysicianFax = Normalize(physicianFax);
        PhysicianNpi = Normalize(physicianNpi);
        PcosRegistered = Normalize(pcosRegistered);

        SecondaryDiagnosis =
            Normalize(secondaryDiagnosis);

        ReferralNotes =
            Normalize(referralNotes);

        InternalNotes =
            Normalize(internalNotes);

        Status =
            ReferralStatus.Received;
    }

    public void Assign(Guid userId)
    {
        AssignedUserId = userId;

        AssignedAt = DateTime.UtcNow;

        Status = ReferralStatus.Assigned;
    }

    public void MarkUnderReview()
        => Status = ReferralStatus.UnderReview;

    public void ConvertToPatient(Guid patientId)
    {
        PatientId = patientId;

        Status = ReferralStatus.ConvertedToPatient;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    public void UpdateDraft(
    string referralNumber,
    DateTime? referralDate,
    string? source,
    string? referralType,
    string? referralChannel,
    string? priority,
    Guid? disciplineId,
    string? visitPriority,
    string? caseStatus,
    string? primaryInsurance,
    string? insuranceMemberId,
    bool authorizationRequired,
    string? referringPhysician,
    string? physicianPhone,
    string? secondaryDiagnosis,
    string? referralNotes,
    string? internalNotes)
    {
        if (Status != ReferralStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft referrals can be edited as drafts.");
        }

        ReferralNumber = referralNumber.Trim();

        ReferralDate = referralDate ?? ReferralDate;

        Source = Normalize(source);

        ReferralType = Normalize(referralType);

        ReferralChannel = Normalize(referralChannel);

        Priority = Normalize(priority);

        DisciplineId = disciplineId;

        VisitPriority = Normalize(visitPriority);

        CaseStatus = Normalize(caseStatus);

        PrimaryInsurance =
            Normalize(primaryInsurance);

        InsuranceMemberId =
            Normalize(insuranceMemberId);

        AuthorizationRequired =
            authorizationRequired;

        ReferringPhysician =
            Normalize(referringPhysician);

        PhysicianPhone =
            Normalize(physicianPhone);

        SecondaryDiagnosis =
            Normalize(secondaryDiagnosis);

        ReferralNotes =
            Normalize(referralNotes);

        InternalNotes =
            Normalize(internalNotes);
    }

    public void UpdateEditableDetails(
        DateTime? referralDate, string? source, string? referralType, string? referralChannel,
        string? priority, string? visitPriority, string? caseStatus, string? referringPhysician,
        string? physicianPhone, string? physicianFax, string? physicianNpi, string? pcosRegistered,
        string? secondaryDiagnosis, string? referralNotes, string? internalNotes)
    {
        if (referralDate.HasValue && referralDate.Value != default)
            ReferralDate = referralDate.Value;
        Source = Normalize(source);
        ReferralType = Normalize(referralType);
        ReferralChannel = Normalize(referralChannel);
        Priority = Normalize(priority);
        VisitPriority = Normalize(visitPriority);
        CaseStatus = Normalize(caseStatus);
        ReferringPhysician = Normalize(referringPhysician);
        PhysicianPhone = Normalize(physicianPhone);
        PhysicianFax = Normalize(physicianFax);
        PhysicianNpi = Normalize(physicianNpi);
        PcosRegistered = Normalize(pcosRegistered);
        SecondaryDiagnosis = Normalize(secondaryDiagnosis);
        ReferralNotes = Normalize(referralNotes);
        InternalNotes = Normalize(internalNotes);
    }

    public void UpdateInternalNotes(string? internalNotes)
    {
        InternalNotes = Normalize(internalNotes);
    }

    public void UpdateTrackerDetails(
        string? postedOn, string? trackerStatus, DateOnly? estimatedDischargeDate,
        string? primaryInsurance, string? source, string? secondCoordinatorCall,
        string? thirdCoordinatorCall, string? resolution)
    {
        PostedOn = Normalize(postedOn);
        TrackerStatus = Normalize(trackerStatus);
        EstimatedDischargeDate = estimatedDischargeDate;
        PrimaryInsurance = Normalize(primaryInsurance);
        Source = Normalize(source);
        SecondCoordinatorCall = Normalize(secondCoordinatorCall);
        ThirdCoordinatorCall = Normalize(thirdCoordinatorCall);
        Resolution = Normalize(resolution);
    }

    public void SetInitialTrackerDetails(
        string? postedOn, string? trackerStatus, DateOnly? estimatedDischargeDate,
        string? trackerCoordinatorName, string? firstMarketingCall,
        string? secondCoordinatorCall, string? thirdCoordinatorCall, string? resolution)
    {
        PostedOn = Normalize(postedOn);
        TrackerStatus = Normalize(trackerStatus);
        EstimatedDischargeDate = estimatedDischargeDate;
        TrackerCoordinatorName = Normalize(trackerCoordinatorName);
        FirstMarketingCall = Normalize(firstMarketingCall);
        SecondCoordinatorCall = Normalize(secondCoordinatorCall);
        ThirdCoordinatorCall = Normalize(thirdCoordinatorCall);
        Resolution = Normalize(resolution);
    }

    public void MarkAsDraft()
    {
        Status = ReferralStatus.Draft;
    }
}
