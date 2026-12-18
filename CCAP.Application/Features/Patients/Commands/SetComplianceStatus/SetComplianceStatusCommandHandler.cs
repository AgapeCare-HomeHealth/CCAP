using CCAP.Application.Abstractions.Persistence;
using CCAP.Application.Features.Patients;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.SetComplianceStatus;

public sealed class SetComplianceStatusCommandHandler : IRequestHandler<SetComplianceStatusCommand>
{
    private readonly IPatientRepository _patients;
    private readonly IComplianceRepository _compliance;
    private readonly IUnitOfWork _unit;
    private readonly IPatientAuditLogRepository _audit;
    private readonly IPatientTaskRepository _tasks;

    public SetComplianceStatusCommandHandler(
        IPatientRepository patients,
        IComplianceRepository compliance,
        IUnitOfWork unit,
        IPatientAuditLogRepository audit,
        IPatientTaskRepository tasks)
    {
        _patients = patients;
        _compliance = compliance;
        _unit = unit;
        _audit = audit;
        _tasks = tasks;
    }

    public async Task Handle(SetComplianceStatusCommand request, CancellationToken cancellationToken)
    {
        var status = request.Status?.Trim();
        if (status is null || !(status.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
                                status.Equals("No", StringComparison.OrdinalIgnoreCase) ||
                                status.Equals("N/A", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Status must be Yes, No, or N/A.");

        var patient = await _patients.GetByIdForUpdateAsync(request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");
        var code = request.RequirementCode.Trim().ToUpperInvariant();
        var allRecords = await _compliance.GetByPatientAsync(request.PatientId, cancellationToken);
        var matchingRecords = allRecords
            .Where(record => string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (matchingRecords.Count == 0)
            throw new KeyNotFoundException($"Compliance requirement '{code}' was not found.");

        var representativeRecord = matchingRecords[0];
        var oldStatus = representativeRecord.ComplianceStatus ?? (representativeRecord.IsCompleted ? "Yes" : "");
        var changed = matchingRecords.Any(record =>
            !string.Equals(record.ComplianceStatus ?? (record.IsCompleted ? "Yes" : ""), status,
                StringComparison.OrdinalIgnoreCase));

        if (changed)
        {
            foreach (var record in matchingRecords)
                record.SetStatus(status, request.UserId);

            if (code == "INSURANCE_VERIFICATION")
            {
                if (matchingRecords[0].IsCompleted && !patient.InsuranceVerifiedAt.HasValue)
                    patient.VerifyInsurance(request.UserId);
                else if (!matchingRecords[0].IsCompleted)
                    patient.ClearInsuranceVerification();
            }

            var newStatus = status.Equals("N/A", StringComparison.OrdinalIgnoreCase)
                ? "N/A"
                : status.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? "Completed" : "Pending";
            patient.Activities.Add(new Activity(patient.PatientId, request.UserId, "Compliance",
                "Compliance status changed", $"{code}: {oldStatus} → {status}."));
            await _audit.AddAsync(new PatientAuditLog(patient.PatientId, request.UserId, "Compliance",
                representativeRecord.ComplianceRecordId.ToString(), "UPDATE", oldStatus, newStatus,
                $"{code} compliance status changed from {oldStatus} to {status}."), cancellationToken);
        }

        if (patient.Referrals.Count > 0)
        {
            if (patient.InsuranceVerifiedAt.HasValue &&
                PatientWorkflowStageRules.ShouldBeActiveAfterAdmission(patient, allRecords))
                patient.ActivateAfterAdmission();
            else
                patient.ReturnToPendingForAdmission();
        }

        await PatientComplianceTaskSynchronizer.EnsureAsync(patient, code, _tasks, _compliance, cancellationToken);
        await _unit.SaveChangesAsync(cancellationToken);
    }
}
