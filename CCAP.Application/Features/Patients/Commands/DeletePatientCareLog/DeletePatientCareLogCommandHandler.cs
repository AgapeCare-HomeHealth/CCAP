using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientCareLog;

public sealed class DeletePatientCareLogCommandHandler : IRequestHandler<DeletePatientCareLogCommand>
{
    private readonly IPatientCareLogRepository _careLogs;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientCareLogCommandHandler(
        IPatientCareLogRepository careLogs,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _careLogs = careLogs;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeletePatientCareLogCommand request, CancellationToken cancellationToken)
    {
        var careLog = await _careLogs.GetForUpdateAsync(
            request.PatientId,
            request.CareLogId,
            cancellationToken)
            ?? throw new KeyNotFoundException("Care log not found.");

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.DeletedByUserId,
                "PatientCareLog",
                request.CareLogId.ToString(),
                "DELETE",
                JsonSerializer.Serialize(new
                {
                    careLog.LogType,
                    careLog.Item,
                    careLog.Quantity,
                    careLog.Status
                }),
                null,
                "Care log deleted."),
            cancellationToken);

        _careLogs.Remove(careLog);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
