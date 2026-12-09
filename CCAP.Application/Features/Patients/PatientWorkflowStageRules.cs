using CCAP.Domain.Entities;

namespace CCAP.Application.Features.Patients;

/// <summary>
/// Shared stage definitions and completion checks for the patient workflow.
/// Individual compliance items may be completed at any time; stage progression
/// is calculated separately and remains sequential.
/// </summary>
internal static class PatientWorkflowStageRules
{
    internal static readonly string[] Admission =
    [
        "PRE_AUTH_RECEIVED", "PRO_RECEIVED", "H_AND_P_RECEIVED", "F2F_RECEIVED", "PCP_CONFIRMED"
    ];

    internal static readonly string[] Soc =
    [
        "DME_MED_SUPPLY", "SIGNED_CONSENTS", "NOA_FILED",
        "OASIS_SOC_COMPLETE", "AVS_RECEIVED", "POC_CREATED", "POC_SIGNED",
        "ORDERS_SIGNED", "DOCS_UPLOADED"
    ];

    // Only explicit Yes/No/N/A checklist items belong to workflow progression.
    internal static readonly string[] OngoingCare =
    [
        "CASE_MIX_IDENTIFIED", "CASE_MIX_PLOTTED", "QA_APPROVAL"
    ];

    internal static readonly string[] RecertificationCycleRequirements =
    [
        "CASE_MIX_IDENTIFIED", "CASE_MIX_PLOTTED", "QA_APPROVAL",
        "POC_CREATED", "POC_SIGNED", "DOCS_UPLOADED", "ORDERS_SIGNED"
    ];
    // Recertification is now tracked as repeatable records on the patient workflow
    // details, rather than as a single Yes/No compliance requirement. This legacy
    // stage remains a transition checkpoint after Ongoing Care; it must not require
    // a recertification record before a patient can receive a final outcome (for
    // example, when the patient is discharged before another recertification).
    internal static readonly string[] RecertOrDischarge = [];

    internal static readonly string[] Discharge =
    [
        "DISCHARGE_SUMMARY_SIGNED", "NOMNC_SIGNED"
    ];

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
                .Where(record => record.OngoingCareItems is { Count: > 0 })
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
