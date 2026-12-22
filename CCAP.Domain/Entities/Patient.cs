using CCAP.Domain.Enums;

namespace CCAP.Domain.Entities;

public sealed class Patient
{
    private Patient()
    {
    }

    public Guid PatientId { get; private set; }

    public string MRN { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string MiddleName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public DateOnly? DateOfBirth { get; private set; }

    public string? Gender { get; private set; }

    public string? PrimaryDiagnosis { get; private set; }

    public string? SecondaryDiagnosis { get; private set; }

    public string? Address { get; private set; }

    public string? City { get; private set; }

    public string? State { get; private set; }

    public string? ZipCode { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? AlternatePhone { get; private set; }

    public string? EmergencyContactName { get; private set; }

    public string? EmergencyContactRelationship { get; private set; }

    public string? EmergencyContactPhone { get; private set; }

    public string? EmergencyContactsJson { get; private set; }

    public void SetEmergencyContactsJson(string? value) => EmergencyContactsJson = Normalize(value);

    public string? PrimaryInsurance { get; private set; }

    public string? InsuranceMemberId { get; private set; }

    public DateOnly? AuthorizationDate { get; private set; }

    // Workflow tracker fields reflected from the Excel workflow.
    public DateOnly? PreAuthDueDate { get; private set; }
    public int? NumberOfVisits { get; private set; }
    public string? CaseMixType { get; private set; }
    public string? HospitalDcSummaryNotes { get; private set; }
    public string? DmeMedSupplyNotes { get; private set; }
    public string? SocFeedbackFromPatient { get; private set; }
    public string? HighLevelOfCareSpecialNeeds { get; private set; }
    public DateOnly? TifDate { get; private set; }
    public DateOnly? RocDate { get; private set; }
    public DateOnly? RecertDate { get; private set; }
    public bool? PcpPtNotified { get; private set; }
    public string RecertificationRecordsJson { get; private set; } = "[]";
    public void SetRecertificationRecordsJson(string value) => RecertificationRecordsJson = string.IsNullOrWhiteSpace(value) ? "[]" : value;
    public DateOnly? DischargeDate { get; private set; }
    public string? DischargeFeedback { get; private set; }
    public string? TransferDestination { get; private set; }
    public DateOnly? TransferDate { get; private set; }
    public string? TransferReason { get; private set; }

    public int? ApprovedVisits { get; private set; }

    public bool AuthorizationRequired { get; private set; }

    public DateTime? InsuranceVerifiedAt { get; private set; }

    public Guid? InsuranceVerifiedByUserId { get; private set; }

    public string? ReferringPhysician { get; private set; }

    public string? PhysicianPhone { get; private set; }

    public string? ReferralNotes { get; private set; }

    public PatientStatus Status { get; private set; }

    public Guid? CoordinatorId { get; private set; }

    public Guid? SecondaryCoordinatorId { get; private set; }

    public Guid? BackupCoordinatorId { get; private set; }

    public Guid? ClinicianId { get; private set; }

    public DateOnly? SocDate { get; private set; }

    public DateTime? CareCompletedAt { get; private set; }

    public Guid? FinalizedByUserId { get; private set; }

    public string? FinalStatus { get; private set; }

    public DateTime? ArchivedAt { get; private set; }

    public Guid? ArchivedByUserId { get; private set; }

    public ApplicationUser? Coordinator { get; private set; }

    public ApplicationUser? SecondaryCoordinator { get; private set; }

    public ApplicationUser? BackupCoordinator { get; private set; }

    public ApplicationUser? Clinician { get; private set; }

    public ICollection<Referral> Referrals { get; private set; }
        = new List<Referral>();

    public ICollection<CallNote> CallNotes { get; private set; }
        = new List<CallNote>();

    public ICollection<Assessment> Assessments { get; private set; }
        = new List<Assessment>();

    public ICollection<ComplianceRecord> ComplianceRecords { get; private set; }
        = new List<ComplianceRecord>();

    public ICollection<PatientTask> Tasks { get; private set; }
        = new List<PatientTask>();

    public ICollection<Activity> Activities { get; private set; }
        = new List<Activity>();

    public ICollection<Visit> Visits { get; private set; }
        = new List<Visit>();

    public Patient(
        string mrn,
        string firstName,
        string lastName)
    {
        if (string.IsNullOrWhiteSpace(mrn))
            throw new ArgumentException(
                "MRN is required.",
                nameof(mrn));

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException(
                "First name is required.",
                nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException(
                "Last name is required.",
                nameof(lastName));

        PatientId = Guid.NewGuid();

        MRN = mrn.Trim();

        FirstName = firstName.Trim();

        LastName = lastName.Trim();

        Status = PatientStatus.Pending;
    }

    public void ActivateAfterAdmission()
    {
        if (Status == PatientStatus.Pending)
            Status = PatientStatus.Active;
    }

    public void ReturnToPendingForAdmission()
    {
        if (Status == PatientStatus.Active)
            Status = PatientStatus.Pending;
    }

    public void MarkAsTif()
    {
        if (Status is PatientStatus.Pending or PatientStatus.Active)
            Status = PatientStatus.Tif;
    }

    public void ApplyReferralIntake(
        string? middleName,
        DateOnly? dateOfBirth,
        string? gender,
        string? primaryDiagnosis,
        string? secondaryDiagnosis,
        string? address,
        string? city,
        string? state,
        string? zipCode,
        string? phoneNumber,
        string? alternatePhone,
        string? emergencyContactName,
        string? emergencyContactRelationship,
        string? emergencyContactPhone,
        string? primaryInsurance,
        string? insuranceMemberId,
        DateOnly? authorizationDate,
        int? approvedVisits,
        bool authorizationRequired,
        string? referringPhysician,
        string? physicianPhone,
        string? referralNotes,
        Guid? coordinatorId,
        Guid? secondaryCoordinatorId,
        Guid? clinicianId,
        DateOnly? socDate)
    {
        MiddleName = middleName?.Trim() ?? string.Empty;

        DateOfBirth = dateOfBirth;

        Gender = Normalize(gender);

        PrimaryDiagnosis = Normalize(primaryDiagnosis);

        SecondaryDiagnosis = Normalize(secondaryDiagnosis);

        Address = Normalize(address);

        City = Normalize(city);

        State = Normalize(state);

        ZipCode = Normalize(zipCode);

        PhoneNumber = Normalize(phoneNumber);

        AlternatePhone = Normalize(alternatePhone);

        EmergencyContactName =
            Normalize(emergencyContactName);

        EmergencyContactRelationship =
            Normalize(emergencyContactRelationship);

        EmergencyContactPhone =
            Normalize(emergencyContactPhone);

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

        ReferralNotes =
            Normalize(referralNotes);

        SetCoordinatorAssignments(coordinatorId, secondaryCoordinatorId);

        ClinicianId = clinicianId;

        SocDate = socDate;
    }

    public void UpdateEditableProfile(
        string mrn, string firstName, string? middleName, string lastName, DateOnly? socDate,
        DateOnly? dateOfBirth, string? gender, string? primaryDiagnosis, string? secondaryDiagnosis,
        string? address, string? city, string? state, string? zipCode, string? phoneNumber,
        string? alternatePhone, string? emergencyContactName, string? emergencyContactRelationship,
        string? emergencyContactPhone, string? referringPhysician, string? physicianPhone, string? referralNotes)
    {
        UpdateBasicInformation(mrn, firstName, middleName, lastName, socDate);
        DateOfBirth = dateOfBirth;
        Gender = Normalize(gender);
        PrimaryDiagnosis = Normalize(primaryDiagnosis);
        SecondaryDiagnosis = Normalize(secondaryDiagnosis);
        Address = Normalize(address);
        City = Normalize(city);
        State = Normalize(state);
        ZipCode = Normalize(zipCode);
        PhoneNumber = Normalize(phoneNumber);
        AlternatePhone = Normalize(alternatePhone);
        EmergencyContactName = Normalize(emergencyContactName);
        EmergencyContactRelationship = Normalize(emergencyContactRelationship);
        EmergencyContactPhone = Normalize(emergencyContactPhone);
        ReferringPhysician = Normalize(referringPhysician);
        PhysicianPhone = Normalize(physicianPhone);
        ReferralNotes = Normalize(referralNotes);
    }

    public void UpdateBasicInformation(
        string mrn,
        string firstName,
        string? middleName,
        string lastName,
        DateOnly? socDate)
    {
        if (string.IsNullOrWhiteSpace(mrn))
            throw new ArgumentException("MRN is required.", nameof(mrn));
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));

        MRN = mrn.Trim();
        FirstName = firstName.Trim();
        MiddleName = middleName?.Trim() ?? string.Empty;
        LastName = lastName.Trim();
        SocDate = socDate;
    }

    public void UpdateInsurance(
    string? primaryInsurance,
    string? insuranceMemberId,
    DateOnly? authorizationDate,
    int? approvedVisits,
    bool authorizationRequired)
    {
        PrimaryInsurance =
            string.IsNullOrWhiteSpace(primaryInsurance)
                ? null
                : primaryInsurance.Trim();

        InsuranceMemberId =
            string.IsNullOrWhiteSpace(insuranceMemberId)
                ? null
                : insuranceMemberId.Trim();

        AuthorizationDate =
            authorizationDate;

        ApprovedVisits =
            approvedVisits;

        AuthorizationRequired =
            authorizationRequired;
    }

    public void ClearInsuranceVerification()
    {
        InsuranceVerifiedAt = null;
        InsuranceVerifiedByUserId = null;
        ReturnToPendingForInsuranceReverification();
    }

    public void VerifyInsurance(Guid verifiedByUserId)
    {
        if (string.IsNullOrWhiteSpace(PrimaryInsurance))
        {
            throw new InvalidOperationException(
                "Primary insurance is required before insurance can be verified.");
        }

        InsuranceVerifiedAt =
            DateTime.UtcNow;

        InsuranceVerifiedByUserId =
            verifiedByUserId;
    }

    public void RequireInsuranceReverification()
    {
        InsuranceVerifiedAt = null;

        InsuranceVerifiedByUserId = null;
        ReturnToPendingForInsuranceReverification();
    }

    private void ReturnToPendingForInsuranceReverification()
    {
        if (Status == PatientStatus.Active)
            Status = PatientStatus.Pending;
    }

    public void UpdateContact(
        string? address,
        string? phoneNumber)
    {
        Address = address;

        PhoneNumber = phoneNumber;
    }

    public void SetCoordinator(Guid? userId)
        => CoordinatorId = userId;

    public void SetSecondaryCoordinator(Guid? userId)
        => SecondaryCoordinatorId = userId;

    public void SetBackupCoordinator(Guid? userId)
    {
        if (userId.HasValue && (userId == CoordinatorId || userId == SecondaryCoordinatorId))
            throw new InvalidOperationException("Backup CC must be different from the Primary and Secondary CC.");
        BackupCoordinatorId = userId;
    }

    public void SetCoordinatorAssignments(Guid? primaryCoordinatorId, Guid? secondaryCoordinatorId)
    {
        if (primaryCoordinatorId.HasValue && primaryCoordinatorId == secondaryCoordinatorId)
            throw new InvalidOperationException("Primary and Secondary CC must be different users.");
        CoordinatorId = primaryCoordinatorId;
        SecondaryCoordinatorId = secondaryCoordinatorId;
    }

    public void SetClinician(Guid? userId)
        => ClinicianId = userId;

    public void SetSocDate(DateOnly? date)
        => SocDate = date;

    public void UpdateWorkflowDetails(
        DateOnly? preAuthDueDate,
        int? numberOfVisits,
        string? caseMixType,
        string? hospitalDcSummaryNotes,
        string? dmeMedSupplyNotes,
        string? socFeedbackFromPatient,
        DateOnly? tifDate,
        DateOnly? rocDate,
        DateOnly? recertDate,
        bool? pcpPtNotified,
        DateOnly? dischargeDate,
        string? dischargeFeedback,
        string? transferDestination,
        DateOnly? transferDate,
        string? transferReason,
        string? highLevelOfCareSpecialNeeds = null)
    {
        if (numberOfVisits.HasValue && numberOfVisits.Value < 0)
            throw new ArgumentException("Number of visits cannot be negative.", nameof(numberOfVisits));

        PreAuthDueDate = preAuthDueDate;
        NumberOfVisits = numberOfVisits;
        CaseMixType = Normalize(caseMixType);
        HospitalDcSummaryNotes = Normalize(hospitalDcSummaryNotes);
        DmeMedSupplyNotes = Normalize(dmeMedSupplyNotes);
        SocFeedbackFromPatient = Normalize(socFeedbackFromPatient);
        HighLevelOfCareSpecialNeeds = Normalize(highLevelOfCareSpecialNeeds);
        TifDate = tifDate;
        RocDate = rocDate;
        RecertDate = recertDate;
        PcpPtNotified = pcpPtNotified;
        DischargeDate = dischargeDate;
        DischargeFeedback = Normalize(dischargeFeedback);
        TransferDestination = Normalize(transferDestination);
        TransferDate = transferDate;
        TransferReason = Normalize(transferReason);
    }

    public void UpdateStatusFromTifAndRocDates(DateOnly? latestRecertDate = null)
    {
        if (TifDate.HasValue && latestRecertDate.HasValue && latestRecertDate.Value > TifDate.Value && Status == PatientStatus.Tif)
            Status = PatientStatus.Active;
        else if (TifDate.HasValue && !RocDate.HasValue && Status == PatientStatus.Active &&
                 (!latestRecertDate.HasValue || latestRecertDate.Value <= TifDate.Value))
            Status = PatientStatus.Tif;
        else if (TifDate.HasValue && RocDate.HasValue && Status == PatientStatus.Tif)
            Status = PatientStatus.Active;
    }

    public void CompleteCare(
        string finalStatus,
        Guid finalizedByUserId,
        bool hadDischargeDateBeforeFinalOutcome)
    {
        var isOpenDischargeEpisode =
            hadDischargeDateBeforeFinalOutcome &&
            Status is not (PatientStatus.Completed or PatientStatus.Cancelled or PatientStatus.Archived) &&
            !string.Equals(finalStatus, "Transferred", StringComparison.OrdinalIgnoreCase);
        if (Status != PatientStatus.Active && !isOpenDischargeEpisode)
            throw new InvalidOperationException(
                "Only an active patient, or an open patient with a previously recorded discharge date, can complete a discharge outcome.");

        if (string.IsNullOrWhiteSpace(finalStatus))
            throw new ArgumentException(
                "Final status is required.",
                nameof(finalStatus));

        FinalStatus = finalStatus.Trim();

        FinalizedByUserId = finalizedByUserId;

        CareCompletedAt = DateTime.UtcNow;

        // A permanent transfer is a terminal episode outcome, but it is not
        // a discharge. Keep DischargeDate empty for transferred episodes.
        if (!string.Equals(FinalStatus, "Transferred", StringComparison.OrdinalIgnoreCase))
            DischargeDate ??= DateOnly.FromDateTime(DateTime.UtcNow);

        // A recorded final outcome closes the episode and moves the patient
        // out of the active list immediately. FinalStatus remains the visible
        // outcome; Archived is the internal list-membership state.
        ArchivedByUserId = finalizedByUserId;
        ArchivedAt = DateTime.UtcNow;
        Status = PatientStatus.Archived;
    }

    public void MarkImportedAsDischarged(Guid finalizedByUserId)
    {
        FinalStatus = "Discharged";
        FinalizedByUserId = finalizedByUserId;
        CareCompletedAt ??= DateTime.UtcNow;
        DischargeDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        ArchivedByUserId = finalizedByUserId;
        ArchivedAt ??= DateTime.UtcNow;
        Status = PatientStatus.Archived;
    }

    public void MarkNonAdmit(Guid finalizedByUserId)
    {
        if (Status == PatientStatus.Archived)
            throw new InvalidOperationException("This patient is already archived.");

        FinalStatus = "Non-Admit";
        FinalizedByUserId = finalizedByUserId;
        CareCompletedAt = DateTime.UtcNow;
        ArchivedByUserId = finalizedByUserId;
        ArchivedAt = DateTime.UtcNow;
        Status = PatientStatus.Archived;
    }

    public void Archive(Guid archivedByUserId)
    {
        if (Status != PatientStatus.Completed)
            throw new InvalidOperationException(
                "Only a patient with completed care can be archived.");

        ArchivedByUserId = archivedByUserId;

        ArchivedAt = DateTime.UtcNow;

        Status = PatientStatus.Archived;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
