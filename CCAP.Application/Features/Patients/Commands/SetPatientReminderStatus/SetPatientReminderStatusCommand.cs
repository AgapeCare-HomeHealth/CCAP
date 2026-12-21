using MediatR;

namespace CCAP.Application.Features.Patients.Commands.SetPatientReminderStatus;

public sealed record SetPatientReminderStatusCommand(Guid ReminderId, Guid UserId, string Status) : IRequest;
