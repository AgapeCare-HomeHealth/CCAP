using MediatR;

namespace CCAP.Application.Features.Patients.Queries.GetPatientReminders;

public sealed record GetPatientRemindersQuery(Guid PatientId, Guid UserId, bool ViewAll) : IRequest<List<PatientReminderDto>>;
