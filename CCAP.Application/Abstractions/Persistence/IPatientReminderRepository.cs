using CCAP.Domain.Entities;

namespace CCAP.Application.Abstractions.Persistence;

public interface IPatientReminderRepository
{
    Task<List<PatientReminder>> GetForPatientAsync(Guid patientId, Guid userId, bool viewAll, CancellationToken cancellationToken);
    Task<List<PatientReminder>> GetForDashboardAsync(Guid userId, bool viewAll, CancellationToken cancellationToken);
    Task<PatientReminder?> GetByIdForUpdateAsync(Guid reminderId, CancellationToken cancellationToken);
    Task AddAsync(PatientReminder reminder, CancellationToken cancellationToken);
}
