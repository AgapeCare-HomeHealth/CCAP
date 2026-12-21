using MediatR;

namespace CCAP.Application.Features.Patients.Commands.CreatePatientReminder;

public sealed record CreatePatientReminderCommand(Guid PatientId, Guid UserId, string Title, DateOnly DueDate) : IRequest<Guid>;
