using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientRemark;

public sealed class UpdatePatientRemarkCommandHandler
    : IRequestHandler<UpdatePatientRemarkCommand>
{
    private readonly IPatientRepository _patients;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPatientAuditLogRepository _auditLogs;

    public UpdatePatientRemarkCommandHandler(
        IPatientRepository patients,
        IUnitOfWork unitOfWork,
        IPatientAuditLogRepository auditLogs)
    {
        _patients = patients;
        _unitOfWork = unitOfWork;
        _auditLogs = auditLogs;
    }

    public async Task Handle(
        UpdatePatientRemarkCommand request,
        CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdForUpdateAsync(
            request.PatientId,
            cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");

        var referral = patient.Referrals
            .OrderByDescending(item => item.ReferralDate)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("This patient has no referral to attach a remark to.");

        var previousRemark = referral.InternalNotes;
        var updatedRemark = string.IsNullOrWhiteSpace(request.Remark)
            ? null
            : request.Remark.Trim();

        if (string.Equals(previousRemark, updatedRemark, StringComparison.Ordinal))
            return;

        referral.UpdateInternalNotes(request.Remark);
        patient.Activities.Add(new Activity(
            patient.PatientId,
            request.UpdatedByUserId,
            "Patient",
            "Patient remark updated",
            "The patient remark was updated."));

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                patient.PatientId,
                request.UpdatedByUserId,
                "Referral",
                referral.ReferralId.ToString(),
                "UPDATE",
                JsonSerializer.Serialize(new { InternalNotes = previousRemark }),
                JsonSerializer.Serialize(new { InternalNotes = updatedRemark }),
                "Patient remark updated from the patient list."),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
