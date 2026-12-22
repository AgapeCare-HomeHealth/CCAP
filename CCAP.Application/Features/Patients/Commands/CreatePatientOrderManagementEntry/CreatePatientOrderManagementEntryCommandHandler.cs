using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.CreatePatientOrderManagementEntry;

public sealed class CreatePatientOrderManagementEntryCommandHandler : IRequestHandler<CreatePatientOrderManagementEntryCommand, Guid>
{
    private readonly IPatientRepository _patients;
    private readonly IPatientOrderManagementRepository _entries;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePatientOrderManagementEntryCommandHandler(
        IPatientRepository patients,
        IPatientOrderManagementRepository entries,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _patients = patients;
        _entries = entries;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePatientOrderManagementEntryCommand request, CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdForWorkflowUpdateAsync(request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found.");

        var entry = new PatientOrderManagementEntry(
            request.PatientId, request.CreatedByUserId, request.PatientName, request.ActivityType,
            request.OrderDate, request.Label, request.DueDate, request.Status);
        await _entries.AddAsync(entry, cancellationToken);

        var values = new
        {
            entry.PatientName, entry.ActivityType, entry.OrderDate, entry.Label, entry.DueDate, entry.Status
        };
        patient.Activities.Add(new Activity(
            patient.PatientId,
            request.CreatedByUserId,
            "Care",
            "Order management entry added",
            $"{entry.PatientName}: {entry.ActivityType}"));
        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.CreatedByUserId,
                "PatientOrderManagementEntry",
                entry.PatientOrderManagementEntryId.ToString(),
                "CREATE",
                null,
                JsonSerializer.Serialize(values),
                "Order management entry created."),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entry.PatientOrderManagementEntryId;
    }
}
