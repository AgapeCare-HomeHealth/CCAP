using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.SetPatientReminderStatus;

public sealed class SetPatientReminderStatusCommandHandler : IRequestHandler<SetPatientReminderStatusCommand>
{
    private readonly IPatientReminderRepository _reminders;
    private readonly IUserRepository _users;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;
    public SetPatientReminderStatusCommandHandler(IPatientReminderRepository reminders, IUserRepository users, IPatientAuditLogRepository auditLogs, IUnitOfWork unitOfWork)
    { _reminders = reminders; _users = users; _auditLogs = auditLogs; _unitOfWork = unitOfWork; }

    public async Task Handle(SetPatientReminderStatusCommand request, CancellationToken cancellationToken)
    {
        var reminder = await _reminders.GetByIdForUpdateAsync(request.ReminderId, cancellationToken) ?? throw new KeyNotFoundException("Reminder not found.");
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken) ?? throw new UnauthorizedAccessException("Your account is not active.");
        var canManageAll = string.Equals(user.Role.RoleName, "Administrator", StringComparison.OrdinalIgnoreCase)
            || string.Equals(user.Role.RoleName, "Sub-Administrator", StringComparison.OrdinalIgnoreCase);
        if (!canManageAll && reminder.AssignedToUserId != request.UserId) throw new UnauthorizedAccessException("This reminder belongs to another care coordinator.");
        var oldStatus = reminder.Status;
        switch (request.Status.Trim())
        {
            case PatientReminder.Completed: reminder.Complete(); break;
            case PatientReminder.Cancelled: reminder.Cancel(); break;
            case PatientReminder.Pending: reminder.Reopen(); break;
            default: throw new ArgumentException("Choose a valid reminder status.", nameof(request.Status));
        }
        await _auditLogs.AddAsync(new PatientAuditLog(reminder.PatientId, request.UserId, "PatientReminder",
            reminder.PatientReminderId.ToString(), "UPDATE", System.Text.Json.JsonSerializer.Serialize(new { Status = oldStatus }),
            System.Text.Json.JsonSerializer.Serialize(new { Status = reminder.Status }), "Patient reminder status changed."), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
