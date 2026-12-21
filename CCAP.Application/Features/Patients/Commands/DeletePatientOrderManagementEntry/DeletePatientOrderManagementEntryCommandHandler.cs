using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientOrderManagementEntry;

public sealed class DeletePatientOrderManagementEntryCommandHandler : IRequestHandler<DeletePatientOrderManagementEntryCommand>
{
    private readonly IPatientOrderManagementRepository _entries;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientOrderManagementEntryCommandHandler(
        IPatientOrderManagementRepository entries,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _entries = entries;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeletePatientOrderManagementEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await _entries.GetForUpdateAsync(request.PatientId, request.EntryId, cancellationToken)
            ?? throw new KeyNotFoundException("Order management entry not found.");

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.DeletedByUserId,
                "PatientOrderManagementEntry",
                request.EntryId.ToString(),
                "DELETE",
                JsonSerializer.Serialize(new
                {
                    entry.PatientName, entry.ActivityType, entry.OrderDate, entry.Label, entry.DueDate, entry.Status
                }),
                null,
                "Order management entry deleted."),
            cancellationToken);

        _entries.Remove(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
