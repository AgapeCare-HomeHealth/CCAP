using CCAP.Application.Abstractions.Persistence;
using CCAP.Application.Features.Patients;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UnmarkCompliance;

public sealed class UnmarkComplianceCommandHandler : IRequestHandler<UnmarkComplianceCommand>
{
    private readonly IPatientRepository _patients;
    private readonly IComplianceRepository _compliance;
    private readonly IUnitOfWork _unit;
    private readonly IPatientTaskRepository _tasks;

    public UnmarkComplianceCommandHandler(
        IPatientRepository patients,
        IComplianceRepository compliance,
        IUnitOfWork unit,
        IPatientTaskRepository tasks)
    {
        _patients = patients;
        _compliance = compliance;
        _unit = unit;
        _tasks = tasks;
    }

    public async Task Handle(UnmarkComplianceCommand request, CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdForUpdateAsync(request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");
        var code = request.RequirementCode.Trim().ToUpperInvariant();
        var records = await _compliance.GetByPatientAsync(request.PatientId, cancellationToken);
        var matchingRecords = records
            .Where(record => string.Equals(record.RequirementCode, code, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (matchingRecords.Count == 0)
            throw new KeyNotFoundException($"Compliance requirement '{code}' was not found.");
        if (!matchingRecords.Any(record => record.IsCompleted))
            return;

        foreach (var record in matchingRecords)
            record.RequireReverification();

        if (string.Equals(code, "INSURANCE_VERIFICATION", StringComparison.OrdinalIgnoreCase))
            patient.ClearInsuranceVerification();

        if (patient.Referrals.Count > 0)
        {
            if (patient.InsuranceVerifiedAt.HasValue &&
                PatientWorkflowStageRules.ShouldBeActiveAfterAdmission(patient, records))
                patient.ActivateAfterAdmission();
            else
                patient.ReturnToPendingForAdmission();
        }

        await PatientComplianceTaskSynchronizer.EnsureAsync(patient, code, _tasks, _compliance, cancellationToken);
        await _unit.SaveChangesAsync(cancellationToken);
    }
}
