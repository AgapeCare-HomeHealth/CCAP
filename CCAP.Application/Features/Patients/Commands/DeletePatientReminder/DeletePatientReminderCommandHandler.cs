using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientReminder;

public sealed class DeletePatientReminderCommandHandler : IRequestHandler<DeletePatientReminderCommand>
{
    private readonly IPatientReminderRepository _reminders;
    private readonly IUserRepository _users;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientReminderCommandHandler(IPatientReminderRepository reminders, IUserRepository users,
        IPatientAuditLogRepository auditLogs, IUnitOfWork unitOfWork)
    { _reminders = reminders; _users = users; _auditLogs = auditLogs; _unitOfWork = unitOfWork; }

    public async Task Handle(DeletePatientReminderCommand request, CancellationToken cancellationToken)
    {
        var reminder = await _reminders.GetByIdForUpdateAsync(request.ReminderId, cancellationToken)
            ?? throw new KeyNotFoundException("Reminder not found.");
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("Your account is not active.");
        var canManageAll = string.Equals(user.Role.RoleName, "Administrator", StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.Role.RoleName, "Sub-Administrator", StringComparison.OrdinalIgnoreCase);
        if (!canManageAll && reminder.AssignedToUserId != request.UserId)
            throw new UnauthorizedAccessException("This reminder belongs to another care coordinator.");
        if (reminder.Status == PatientReminder.Deleted) return;

        var oldValues = new { reminder.Title, reminder.DueDate, reminder.Status };
        reminder.Delete();
        await _auditLogs.AddAsync(new PatientAuditLog(reminder.PatientId, request.UserId, "PatientReminder",
            reminder.PatientReminderId.ToString(), "DELETE", System.Text.Json.JsonSerializer.Serialize(oldValues),
            System.Text.Json.JsonSerializer.Serialize(new { Status = reminder.Status }), "Patient reminder deleted."), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
