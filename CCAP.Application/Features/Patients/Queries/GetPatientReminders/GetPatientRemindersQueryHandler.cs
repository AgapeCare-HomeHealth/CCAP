using CCAP.Application.Abstractions.Persistence;
using MediatR;

namespace CCAP.Application.Features.Patients.Queries.GetPatientReminders;

public sealed class GetPatientRemindersQueryHandler : IRequestHandler<GetPatientRemindersQuery, List<PatientReminderDto>>
{
    private readonly IPatientReminderRepository _reminders;
    public GetPatientRemindersQueryHandler(IPatientReminderRepository reminders) => _reminders = reminders;

    public async Task<List<PatientReminderDto>> Handle(GetPatientRemindersQuery request, CancellationToken cancellationToken) =>
        (await _reminders.GetForPatientAsync(request.PatientId, request.UserId, request.ViewAll, cancellationToken))
            .Select(x => new PatientReminderDto
            {
                PatientReminderId = x.PatientReminderId,
                PatientId = x.PatientId,
                PatientName = $"{x.Patient.FirstName} {x.Patient.LastName}".Trim(),
                Title = x.Title,
                DueDate = x.DueDate,
                Status = x.Status,
                AssignedTo = $"{x.AssignedToUser.FirstName} {x.AssignedToUser.LastName}".Trim(),
                AssignedToUserId = x.AssignedToUserId
            }).ToList();
}
