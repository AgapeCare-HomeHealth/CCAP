using CCAP.Domain.Entities;
namespace CCAP.Application.Abstractions.Persistence;
public interface IPatientCareLogRepository
{
    Task AddAsync(PatientCareLog log, CancellationToken cancellationToken);
    Task<List<PatientCareLog>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken);
    Task<PatientCareLog?> GetForUpdateAsync(Guid patientId, Guid careLogId, CancellationToken cancellationToken);
    void Remove(PatientCareLog careLog);
}
