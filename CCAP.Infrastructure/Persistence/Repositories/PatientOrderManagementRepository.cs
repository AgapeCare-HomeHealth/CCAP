using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CCAP.Infrastructure.Persistence.Repositories;

public sealed class PatientOrderManagementRepository : IPatientOrderManagementRepository
{
    private readonly AppDbContext _context;

    public PatientOrderManagementRepository(AppDbContext context) => _context = context;

    public Task AddAsync(PatientOrderManagementEntry entry, CancellationToken cancellationToken) =>
        _context.PatientOrderManagementEntries.AddAsync(entry, cancellationToken).AsTask();

    public Task<List<PatientOrderManagementEntry>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken) =>
        _context.PatientOrderManagementEntries
            .Where(entry => entry.PatientId == patientId)
            .OrderBy(entry => entry.DueDate)
            .ThenByDescending(entry => entry.OrderDate)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<PatientOrderManagementEntry?> GetForUpdateAsync(Guid patientId, Guid entryId, CancellationToken cancellationToken) =>
        _context.PatientOrderManagementEntries.FirstOrDefaultAsync(
            entry => entry.PatientId == patientId && entry.PatientOrderManagementEntryId == entryId,
            cancellationToken);

    public void Remove(PatientOrderManagementEntry entry) => _context.PatientOrderManagementEntries.Remove(entry);
}
