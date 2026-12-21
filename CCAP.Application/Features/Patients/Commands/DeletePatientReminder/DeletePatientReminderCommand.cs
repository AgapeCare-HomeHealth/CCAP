using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientReminder;

public sealed record DeletePatientReminderCommand(Guid ReminderId, Guid UserId) : IRequest;
