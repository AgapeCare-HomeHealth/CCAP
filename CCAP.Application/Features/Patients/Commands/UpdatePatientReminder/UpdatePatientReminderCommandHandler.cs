using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientReminder;

public sealed class UpdatePatientReminderCommandHandler : IRequestHandler<UpdatePatientReminderCommand>
{
    private readonly IPatientReminderRepository _reminders;
    private readonly IUserRepository _users;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePatientReminderCommandHandler(IPatientReminderRepository reminders, IUserRepository users,
        IPatientAuditLogRepository auditLogs, IUnitOfWork unitOfWork)
    { _reminders = reminders; _users = users; _auditLogs = auditLogs; _unitOfWork = unitOfWork; }

    public async Task Handle(UpdatePatientReminderCommand request, CancellationToken cancellationToken)
    {
        var reminder = await _reminders.GetByIdForUpdateAsync(request.ReminderId, cancellationToken)
            ?? throw new KeyNotFoundException("Reminder not found.");
        if (reminder.Status == PatientReminder.Deleted) throw new KeyNotFoundException("Reminder not found.");
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("Your account is not active.");
        var canManageAll = string.Equals(user.Role.RoleName, "Administrator", StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.Role.RoleName, "Sub-Administrator", StringComparison.OrdinalIgnoreCase);
        if (!canManageAll && reminder.AssignedToUserId != request.UserId)
            throw new UnauthorizedAccessException("This reminder belongs to another care coordinator.");

        var oldValues = new { reminder.Title, reminder.DueDate };
        reminder.UpdateDetails(request.Title, request.DueDate);
        await _auditLogs.AddAsync(new PatientAuditLog(reminder.PatientId, request.UserId, "PatientReminder",
            reminder.PatientReminderId.ToString(), "UPDATE", System.Text.Json.JsonSerializer.Serialize(oldValues),
            System.Text.Json.JsonSerializer.Serialize(new { reminder.Title, reminder.DueDate }),
            "Patient reminder details updated."), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
