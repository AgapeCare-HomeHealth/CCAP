using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.MarkPatientNonAdmit;

public sealed class MarkPatientNonAdmitCommandHandler : IRequestHandler<MarkPatientNonAdmitCommand>
{
    private readonly IPatientRepository _patients;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public MarkPatientNonAdmitCommandHandler(
        IPatientRepository patients,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _patients = patients;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(MarkPatientNonAdmitCommand request, CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdForNonAdmitAsync(request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");

        patient.MarkNonAdmit(request.FinalizedByUserId);

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.FinalizedByUserId,
                "Patient",
                request.PatientId.ToString(),
                "UPDATE",
                null,
                JsonSerializer.Serialize(new { FinalStatus = "Non-Admit", Status = "Archived" }),
                "Patient marked as Non-Admit."),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
