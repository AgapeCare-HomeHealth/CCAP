using CCAP.Domain.Entities;

namespace CCAP.Application.Features.Patients;

/// <summary>
/// Shared stage definitions and completion checks for the patient workflow.
/// Individual compliance items may be completed at any time; stage progression
/// is calculated separately and remains sequential.
/// </summary>
public static class PatientWorkflowStageRules
{
    internal static readonly string[] Admission =
    [
        "PRE_AUTH_RECEIVED", "PRO_RECEIVED", "H_AND_P_RECEIVED", "F2F_RECEIVED", "PCP_CONFIRMED"
    ];

    internal static readonly string[] Soc =
    [
        "DME_MED_SUPPLY", "SIGNED_CONSENTS", "NOA_FILED",
        "OASIS_SOC_COMPLETE", "AVS_RECEIVED", "POC_CREATED", "DOCS_UPLOADED_SOC"
    ];

    // Only explicit Yes/No/N/A checklist items belong to workflow progression.
    internal static readonly string[] OngoingCare =
    [
        "CASE_MIX_IDENTIFIED", "CASE_MIX_PLOTTED", "QA_APPROVAL",
        "POC_SIGNED", "DOCS_UPLOADED", "ORDERS_SIGNED"
    ];

    internal static readonly string[] RecertificationCycleRequirements =
    [
        "CASE_MIX_IDENTIFIED", "CASE_MIX_PLOTTED", "QA_APPROVAL",
        "POC_CREATED", "POC_SIGNED", "DOCS_UPLOADED", "ORDERS_SIGNED"
    ];
    // Recertification is tracked as repeatable workflow-detail records. The stage
    // has no standalone compliance codes, but any saved recertification records
    // must have their date, PCP/PT notification, and cycle checklist complete
    // before Recertification can complete. No record is required when no new
    // recertification occurred (for example, discharge before another cycle).
    internal static readonly string[] RecertOrDischarge = [];

    internal static readonly string[] Discharge =
    [
        "DISCHARGE_SUMMARY_SIGNED", "NOMNC_SIGNED"
    ];

    public static string GetMilestone(Patient patient)
    {
        if (!string.IsNullOrWhiteSpace(patient.FinalStatus) ||
            patient.Status == CCAP.Domain.Enums.PatientStatus.Archived)
            return "ARCHIVED";

        var workflowStage = GetCurrentWorkflowStage(patient);
        var dischargeWorkStarted = Discharge.Any(code => patient.ComplianceRecords.Any(record =>
            record.IsCompleted && string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));
        if (patient.DischargeDate.HasValue || dischargeWorkStarted ||
            string.Equals(workflowStage, "Discharge", StringComparison.OrdinalIgnoreCase))
            return "DC CLOSEOUT";

        var recertificationRecords = GetRecertificationRecords(patient);
        var latestEpisodeMilestone = GetLatestEpisodeMilestone(patient, recertificationRecords);
        if (latestEpisodeMilestone is not null)
            return latestEpisodeMilestone;

        return recertificationRecords.Count > 0 ||
            string.Equals(workflowStage, "Recertification", StringComparison.OrdinalIgnoreCase)
            ? "RECERT"
            : workflowStage;
    }

    private static string? GetLatestEpisodeMilestone(
        Patient patient,
        IReadOnlyList<Commands.UpdateWorkflowDetails.RecertificationRecordCommandDto> recertificationRecords)
    {
        // Once a recertification record exists, its last entry represents the
        // current cycle. Dates from earlier recertification entries must not
        // override this cycle's milestone.
        if (recertificationRecords.Count > 0)
        {
            var latestEntry = recertificationRecords[^1];
            var currentCycleMilestones = new List<(DateOnly Date, string Milestone, int TiePriority)>();
            if (latestEntry.OngoingCareTifDate.HasValue)
                currentCycleMilestones.Add((latestEntry.OngoingCareTifDate.Value, "TIF", 1));
            if (latestEntry.OngoingCareRocDate.HasValue)
                currentCycleMilestones.Add((latestEntry.OngoingCareRocDate.Value, "ROC", 2));

            if (currentCycleMilestones.Count == 0)
                return "RECERT";

            return currentCycleMilestones
                .OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.TiePriority)
                .First()
                .Milestone;
        }

        var datedMilestones = new List<(DateOnly Date, string Milestone, int TiePriority)>();
        if (patient.TifDate.HasValue)
            datedMilestones.Add((patient.TifDate.Value, "TIF", 1));
        if (patient.RocDate.HasValue)
            datedMilestones.Add((patient.RocDate.Value, "ROC", 2));
        if (patient.RecertDate.HasValue)
            datedMilestones.Add((patient.RecertDate.Value, "RECERT", 3));

        return datedMilestones.Count == 0
            ? null
            : datedMilestones
                .OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.TiePriority)
                .First()
                .Milestone;
    }

    public static bool ShouldBeActiveAfterAdmission(Patient patient, IEnumerable<ComplianceRecord> records)
    {
        var complianceRecords = records.ToList();
        return IsGroupComplete(patient, complianceRecords, Admission);
    }

    public static int CountCompletedItems(Patient patient, IEnumerable<string> codes) =>
        codes.Count(code => patient.ComplianceRecords.Any(record => record.IsCompleted &&
            string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));

    public static int CountCompletedRecertificationCycleItems(Patient patient) =>
        GetRecertificationRecords(patient)
            .Sum(record => RecertificationCycleRequirements.Count(code => record.OngoingCareItems?.Any(item =>
                string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(item.Status, "YES", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(item.Status, "N/A", StringComparison.OrdinalIgnoreCase))) == true));

    public static int CountOutstandingRecertificationCycleItems(Patient patient) =>
        GetRecertificationRecords(patient)
            .Sum(record => RecertificationCycleRequirements.Count(code => record.OngoingCareItems?.Any(item =>
                string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(item.Status, "YES", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(item.Status, "N/A", StringComparison.OrdinalIgnoreCase))) != true));

    public static int CountCompleteRecertificationRecords(Patient patient) =>
        GetRecertificationRecords(patient).Count(IsRecertificationRecordComplete);

    public static int CountIncompleteRecertificationRecords(Patient patient) =>
        GetRecertificationRecords(patient).Count(record => !IsRecertificationRecordComplete(record));

    public static bool AreRecertificationRecordsComplete(Patient patient) =>
        GetRecertificationRecords(patient).All(IsRecertificationRecordComplete);

    private static bool IsRecertificationRecordComplete(
        Commands.UpdateWorkflowDetails.RecertificationRecordCommandDto record) =>
        record.ReceivedDate.HasValue &&
        (string.Equals(record.PcpPtNotified, "YES", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(record.PcpPtNotified, "N/A", StringComparison.OrdinalIgnoreCase)) &&
        RecertificationCycleRequirements.All(code => record.OngoingCareItems?.Any(item =>
            string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase) &&
            (string.Equals(item.Status, "YES", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(item.Status, "N/A", StringComparison.OrdinalIgnoreCase))) == true);

    public static int CountOutstandingItems(Patient patient)
    {
        var allCodes = Admission.Concat(Soc).Concat(OngoingCare).Concat(Discharge).ToArray();
        var outstanding = allCodes.Count(code => !patient.ComplianceRecords.Any(record =>
            record.IsCompleted && string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));

        if (!patient.InsuranceVerifiedAt.HasValue)
            outstanding++;

        return outstanding + CountOutstandingRecertificationCycleItems(patient)
            + CountIncompleteRecertificationRecords(patient);
    }

    private static List<Commands.UpdateWorkflowDetails.RecertificationRecordCommandDto> GetRecertificationRecords(Patient patient)
    {
        try
        {
            return System.Text.Json.JsonSerializer
                .Deserialize<List<Commands.UpdateWorkflowDetails.RecertificationRecordCommandDto>>(
                    patient.RecertificationRecordsJson) ?? [];
        }
        catch (System.Text.Json.JsonException)
        {
            return [];
        }
    }

    private static bool HasRecertificationRecord(Patient patient)
    {
        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(patient.RecertificationRecordsJson);
            return document.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array &&
                document.RootElement.GetArrayLength() > 0;
        }
        catch (System.Text.Json.JsonException)
        {
            return false;
        }
    }

    private static string GetCurrentWorkflowStage(Patient patient)
    {
        static bool AllComplete(Patient p, IEnumerable<string> codes) =>
            codes.All(code => p.ComplianceRecords.Any(record => record.IsCompleted &&
                string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));

        if (patient.Referrals.Count == 0)
            return "Referral";

        if (!patient.InsuranceVerifiedAt.HasValue)
            return "Insurance";

        if (!AllComplete(patient, Admission))
            return "Admission";

        if (!AllComplete(patient, Soc))
            return "SOC";

        if (!IsGroupComplete(patient, patient.ComplianceRecords, OngoingCare) &&
            !HasRecertificationRecord(patient))
            return "On-Going Care";

        var dischargeWorkStarted = Discharge.Any(code => patient.ComplianceRecords.Any(record =>
            record.IsCompleted && string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));

        return dischargeWorkStarted ? "Discharge" : "Recertification";
    }

    internal static bool IsGroupComplete(Patient patient, IEnumerable<ComplianceRecord> records, IEnumerable<string> codes)
    {
        var items = records.ToList();
        var requirementCodes = codes.ToArray();
        var checklistComplete = requirementCodes.All(code => items.Any(item => item.IsCompleted &&
            string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));

        if (!checklistComplete)
            return false;

        if (!OngoingCare.All(code => requirementCodes.Contains(code, StringComparer.OrdinalIgnoreCase)))
            return true;

        try
        {
            var recertificationRecords = System.Text.Json.JsonSerializer
                .Deserialize<List<Commands.UpdateWorkflowDetails.RecertificationRecordCommandDto>>(
                    patient.RecertificationRecordsJson) ?? [];

            return recertificationRecords
                .All(record => RecertificationCycleRequirements.All(code =>
                record.OngoingCareItems?.Any(item =>
                    string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase) &&
                    (string.Equals(item.Status, "YES", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(item.Status, "N/A", StringComparison.OrdinalIgnoreCase))) == true));
        }
        catch (System.Text.Json.JsonException)
        {
            return false;
        }
    }

}
