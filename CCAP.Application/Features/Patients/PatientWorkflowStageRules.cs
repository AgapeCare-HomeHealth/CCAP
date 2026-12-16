using CCAP.Domain.Entities;

namespace CCAP.Application.Features.Patients;

/// <summary>
/// Shared stage definitions and completion checks for the patient workflow.
/// Individual compliance items may be completed at any time; stage progression
/// is calculated separately and remains sequential.
/// </summary>
public static class PatientWorkflowStageRules
{
    public static IReadOnlyList<string> Admission { get; } =
    [
        "PRE_AUTH_RECEIVED", "PRO_RECEIVED", "H_AND_P_RECEIVED", "F2F_RECEIVED", "PCP_CONFIRMED"
    ];

    public static IReadOnlyList<string> Soc { get; } =
    [
        "DME_MED_SUPPLY", "SIGNED_CONSENTS", "NOA_FILED",
        "OASIS_SOC_COMPLETE", "AVS_RECEIVED", "POC_CREATED", "DOCS_UPLOADED"
    ];

    // Only explicit Yes/No/N/A checklist items belong to workflow progression.
    public static IReadOnlyList<string> OngoingCare { get; } =
    [
        "CASE_MIX_IDENTIFIED", "CASE_MIX_PLOTTED", "QA_APPROVAL",
        "POC_SIGNED", "ONGOING_DOCS_UPLOADED", "ORDERS_SIGNED"
    ];
    // Recertification is now tracked as repeatable records on the patient workflow
    // details, rather than as a single Yes/No compliance requirement. This legacy
    // stage remains a transition checkpoint after Ongoing Care; it must not require
    // a recertification record before a patient can receive a final outcome (for
    // example, when the patient is discharged before another recertification).
    public static IReadOnlyList<string> RecertOrDischarge { get; } = [];

    public static IReadOnlyList<string> Discharge { get; } =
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

        if (patient.TifDate.HasValue && !patient.RocDate.HasValue)
            return "TIF";

        if (string.Equals(workflowStage, "Recertification", StringComparison.OrdinalIgnoreCase) &&
            HasRecertificationRecord(patient))
            return "RECERT";

        if (patient.RocDate.HasValue)
            return "ROC";

        return string.Equals(workflowStage, "Recertification", StringComparison.OrdinalIgnoreCase)
            ? "RECERT"
            : workflowStage;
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

        if (!IsGroupComplete(patient, patient.ComplianceRecords, OngoingCare))
            return "On-Going Care";

        return "Recertification";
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

    internal static bool IsGroupComplete(Patient patient, IEnumerable<ComplianceRecord> records, IEnumerable<string> codes)
    {
        var items = records.ToList();
        return codes.All(code => items.Any(item => item.IsCompleted &&
            string.Equals(item.RequirementCode, code, StringComparison.OrdinalIgnoreCase)));
    }

}
