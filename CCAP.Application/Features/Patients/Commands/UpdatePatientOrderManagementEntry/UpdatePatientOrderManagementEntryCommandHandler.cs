using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientOrderManagementEntry;

public sealed class UpdatePatientOrderManagementEntryCommandHandler : IRequestHandler<UpdatePatientOrderManagementEntryCommand>
{
    private readonly IPatientOrderManagementRepository _entries;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePatientOrderManagementEntryCommandHandler(
        IPatientOrderManagementRepository entries,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _entries = entries;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdatePatientOrderManagementEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await _entries.GetForUpdateAsync(request.PatientId, request.EntryId, cancellationToken)
            ?? throw new KeyNotFoundException("Order management entry not found.");
        var before = JsonSerializer.Serialize(new
        {
            entry.PatientName, entry.ActivityType, entry.OrderDate, entry.Label, entry.DueDate, entry.Status
        });

        entry.Update(request.PatientName, request.ActivityType, request.OrderDate, request.Label, request.DueDate, request.Status);

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.UpdatedByUserId,
                "PatientOrderManagementEntry",
                request.EntryId.ToString(),
                "UPDATE",
                before,
                JsonSerializer.Serialize(new
                {
                    request.PatientName, request.ActivityType, request.OrderDate, request.Label, request.DueDate, request.Status
                }),
                "Order management entry updated."),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
