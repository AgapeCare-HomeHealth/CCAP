using CCAP.Application.Features.Patients;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Enums;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.CompleteCompliance;

public sealed class CompleteComplianceCommandHandler
    : IRequestHandler<CompleteComplianceCommand>
{
    private readonly IPatientRepository _patients;
    private readonly IComplianceRepository _compliance;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPatientTaskRepository _tasks;
    private readonly IPatientAuditLogRepository _auditLogs;

    public CompleteComplianceCommandHandler(
        IPatientRepository patients,
        IComplianceRepository compliance,
        IUnitOfWork unitOfWork, IPatientAuditLogRepository auditLogs, IPatientTaskRepository tasks)
    {
        _patients = patients;
        _compliance = compliance;
        _unitOfWork = unitOfWork;
        _auditLogs = auditLogs;
        _tasks = tasks;
    }

    public async Task Handle(
        CompleteComplianceCommand request,
        CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdForUpdateAsync(
            request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");

        var requirementCode = request.RequirementCode.Trim().ToUpperInvariant();

        var allRecordsAfterUpdate = await _compliance.GetByPatientAsync(request.PatientId, cancellationToken);
        var matchingRecords = allRecordsAfterUpdate
            .Where(record => string.Equals(record.RequirementCode, requirementCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (matchingRecords.Count == 0)
            throw new KeyNotFoundException($"Compliance requirement '{requirementCode}' was not found.");

        if (matchingRecords.All(record => record.IsCompleted))
            return;

        var compliance = matchingRecords.First(record => !record.IsCompleted);

        if (string.Equals(requirementCode, "INSURANCE_VERIFICATION", StringComparison.OrdinalIgnoreCase) && !patient.InsuranceVerifiedAt.HasValue)
            patient.VerifyInsurance(request.CompletedByUserId);

        foreach (var record in matchingRecords.Where(record => !record.IsCompleted))
            record.Complete(request.CompletedByUserId);
        patient.Activities.Add(new CCAP.Domain.Entities.Activity(patient.PatientId, request.CompletedByUserId, "Compliance", "Compliance completed", $"{requirementCode} marked completed."));
        await _auditLogs.AddAsync(new CCAP.Domain.Entities.PatientAuditLog(patient.PatientId, request.CompletedByUserId, "Compliance", compliance.ComplianceRecordId.ToString(), "UPDATE", "Pending", "Completed", $"{requirementCode} completed."), cancellationToken);

        if (patient.Referrals.Count > 0)
        {
            if (patient.InsuranceVerifiedAt.HasValue &&
                PatientWorkflowStageRules.ShouldBeActiveAfterAdmission(patient, allRecordsAfterUpdate))
                patient.ActivateAfterAdmission();
            else
                patient.ReturnToPendingForAdmission();
        }

        await PatientComplianceTaskSynchronizer.EnsureAsync(patient, requirementCode, _tasks, _compliance, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

}
