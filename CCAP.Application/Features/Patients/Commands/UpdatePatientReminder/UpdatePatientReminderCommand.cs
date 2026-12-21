using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientReminder;

public sealed record UpdatePatientReminderCommand(Guid ReminderId, Guid UserId, string Title, DateOnly DueDate) : IRequest;
