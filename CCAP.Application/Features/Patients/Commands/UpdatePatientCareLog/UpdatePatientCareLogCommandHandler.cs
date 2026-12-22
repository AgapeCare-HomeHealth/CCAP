using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientCareLog;

public sealed class UpdatePatientCareLogCommandHandler : IRequestHandler<UpdatePatientCareLogCommand>
{
    private readonly IPatientCareLogRepository _careLogs;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePatientCareLogCommandHandler(
        IPatientCareLogRepository careLogs,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _careLogs = careLogs;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdatePatientCareLogCommand request, CancellationToken cancellationToken)
    {
        var careLog = await _careLogs.GetForUpdateAsync(
            request.PatientId,
            request.CareLogId,
            cancellationToken)
            ?? throw new KeyNotFoundException("Care log not found.");

        if (string.Equals(careLog.LogType, "Wound Supply", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(request.Status))
            throw new ArgumentException("Supply status is required.");

        var before = JsonSerializer.Serialize(new
        {
            careLog.Item,
            careLog.Quantity,
            careLog.Unit,
            careLog.Notes,
            careLog.Status
        });

        careLog.Update(request.Item, request.Quantity, request.Unit, request.Notes, request.Status);

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.UpdatedByUserId,
                "PatientCareLog",
                request.CareLogId.ToString(),
                "UPDATE",
                before,
                JsonSerializer.Serialize(new
                {
                    request.Item,
                    request.Quantity,
                    request.Unit,
                    request.Notes,
                    request.Status
                }),
                "Care log updated."),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
