using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CCAP.Infrastructure.Persistence.Repositories;

public sealed class PatientReminderRepository : IPatientReminderRepository
{
    private readonly AppDbContext _db;
    public PatientReminderRepository(AppDbContext db) => _db = db;

    public Task<List<PatientReminder>> GetForPatientAsync(Guid patientId, Guid userId, bool viewAll, CancellationToken cancellationToken) =>
        QueryVisible(userId, viewAll).Where(x => x.PatientId == patientId && x.Status != PatientReminder.Deleted)
            .OrderBy(x => x.Status == PatientReminder.Pending ? 0 : 1).ThenBy(x => x.DueDate).ToListAsync(cancellationToken);

    public Task<List<PatientReminder>> GetForDashboardAsync(Guid userId, bool viewAll, CancellationToken cancellationToken) =>
        QueryVisible(userId, viewAll).Where(x => x.Status == PatientReminder.Pending)
            .OrderBy(x => x.DueDate).ToListAsync(cancellationToken);

    public Task<PatientReminder?> GetByIdForUpdateAsync(Guid reminderId, CancellationToken cancellationToken) =>
        _db.PatientReminders.Include(x => x.Patient).SingleOrDefaultAsync(x => x.PatientReminderId == reminderId, cancellationToken);

    public Task AddAsync(PatientReminder reminder, CancellationToken cancellationToken) =>
        _db.PatientReminders.AddAsync(reminder, cancellationToken).AsTask();

    private IQueryable<PatientReminder> QueryVisible(Guid userId, bool viewAll) =>
        _db.PatientReminders.AsNoTracking().Include(x => x.Patient).Include(x => x.AssignedToUser)
            .Where(x => viewAll || x.AssignedToUserId == userId);
}
