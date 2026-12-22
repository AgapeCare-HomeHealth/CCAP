using CCAP.Domain.Entities;

namespace CCAP.Application.Abstractions.Persistence;

public interface IPatientOrderManagementRepository
{
    Task AddAsync(PatientOrderManagementEntry entry, CancellationToken cancellationToken);
    Task<List<PatientOrderManagementEntry>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken);
    Task<PatientOrderManagementEntry?> GetForUpdateAsync(Guid patientId, Guid entryId, CancellationToken cancellationToken);
    void Remove(PatientOrderManagementEntry entry);
}
