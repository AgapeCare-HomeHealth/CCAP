using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.CreatePatientReminder;

public sealed class CreatePatientReminderCommandHandler : IRequestHandler<CreatePatientReminderCommand, Guid>
{
    private readonly IPatientRepository _patients;
    private readonly IUserRepository _users;
    private readonly IPatientReminderRepository _reminders;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePatientReminderCommandHandler(IPatientRepository patients, IUserRepository users, IPatientReminderRepository reminders,
        IPatientAuditLogRepository auditLogs, IUnitOfWork unitOfWork)
    { _patients = patients; _users = users; _reminders = reminders; _auditLogs = auditLogs; _unitOfWork = unitOfWork; }

    public async Task<Guid> Handle(CreatePatientReminderCommand request, CancellationToken cancellationToken)
    {
        var patient = await _patients.GetByIdAsync(request.PatientId, cancellationToken) ?? throw new KeyNotFoundException("Patient not found.");
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken) ?? throw new UnauthorizedAccessException("Your account is not active.");
        var isCareCoordinator = string.Equals(user.Role.RoleName, "Care Coordinator", StringComparison.OrdinalIgnoreCase);
        var canManageAll = string.Equals(user.Role.RoleName, "Administrator", StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.Role.RoleName, "Sub-Administrator", StringComparison.OrdinalIgnoreCase);
        if (!canManageAll && (!isCareCoordinator || (patient.CoordinatorId != request.UserId && patient.SecondaryCoordinatorId != request.UserId && patient.BackupCoordinatorId != request.UserId)))
            throw new UnauthorizedAccessException("You do not have access to add a reminder for this patient.");

        var reminder = new PatientReminder(request.PatientId, request.UserId, request.Title, request.DueDate);
        await _reminders.AddAsync(reminder, cancellationToken);
        await _auditLogs.AddAsync(new PatientAuditLog(request.PatientId, request.UserId, "PatientReminder",
            reminder.PatientReminderId.ToString(), "CREATE", null,
            System.Text.Json.JsonSerializer.Serialize(new { reminder.Title, reminder.DueDate, reminder.Status }),
            "Patient reminder created."), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return reminder.PatientReminderId;
    }
}
