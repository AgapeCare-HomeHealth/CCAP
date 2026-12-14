using CCAP.Application.Abstractions.Persistence;using CCAP.Domain.Entities;using Microsoft.EntityFrameworkCore;
namespace CCAP.Infrastructure.Persistence.Repositories;
public sealed class PatientCareLogRepository : IPatientCareLogRepository
{
    private readonly AppDbContext _context;

    public PatientCareLogRepository(AppDbContext context) => _context = context;

    public Task AddAsync(PatientCareLog log, CancellationToken cancellationToken) =>
        _context.PatientCareLogs.AddAsync(log, cancellationToken).AsTask();

    public Task<List<PatientCareLog>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken) =>
        _context.PatientCareLogs
            .Include(x => x.RecordedByUser)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.RecordedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<PatientCareLog?> GetForUpdateAsync(Guid patientId, Guid careLogId, CancellationToken cancellationToken) =>
        _context.PatientCareLogs.FirstOrDefaultAsync(
            x => x.PatientId == patientId && x.PatientCareLogId == careLogId,
            cancellationToken);

    public void Remove(PatientCareLog careLog) => _context.PatientCareLogs.Remove(careLog);
}
