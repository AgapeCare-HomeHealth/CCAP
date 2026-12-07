using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CCAP.Infrastructure.Persistence.Repositories;

public sealed class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _context;

    public PatientRepository(
        AppDbContext context)
    {
        _context = context;
    }


    public Task<Patient?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return _context.Patients

            .Include(x => x.Coordinator)
            .Include(x => x.SecondaryCoordinator)
            .Include(x => x.BackupCoordinator)
            .Include(x => x.Clinician)

            .Include(x => x.Referrals)
                .ThenInclude(x => x.Location)

            .Include(x => x.Referrals)
                .ThenInclude(x => x.Discipline)

            .Include(x => x.Referrals)
                .ThenInclude(x => x.AssignedUser)

            .Include(x => x.Tasks)
                .ThenInclude(x => x.AssignedUser)

            .Include(x => x.ComplianceRecords)

            .Include(x => x.Visits)
                .ThenInclude(x => x.Clinician)

            .Include(x => x.CallNotes)
                .ThenInclude(x => x.RecordedBy)

            .Include(x => x.Assessments)
                .ThenInclude(x => x.CompletedBy)

            .Include(x => x.Activities)
                .ThenInclude(x => x.PerformedBy)

            .AsNoTracking()

            .FirstOrDefaultAsync(
                x => x.PatientId == id,
                cancellationToken);
    }


    public async Task<Patient?> GetByIdForUpdateAsync(
        Guid patientId,
        CancellationToken cancellationToken)
    {
        // Physician and referral fields (fax, NPI, PCOS registration, referral
        // dates/type/source/priority, and referral notes) are stored on Referral.
        // Load the related referrals before the update handler edits the latest one.
        return await _context.Patients
            .Include(x => x.Referrals)
            .Include(x => x.Tasks)
            .Include(x => x.ComplianceRecords)
            .FirstOrDefaultAsync(
                x => x.PatientId == patientId,
                cancellationToken);
    }


    public async Task<Patient?> GetByIdForWorkflowUpdateAsync(
        Guid patientId,
        CancellationToken cancellationToken)
    {
        return await _context.Patients

            .Include(x => x.Tasks)

            .Include(x => x.ComplianceRecords)

            .Include(x => x.Visits)

            .Include(x => x.Activities)

            .FirstOrDefaultAsync(
                x => x.PatientId == patientId,
                cancellationToken);
    }


    public async Task<(IReadOnlyList<Patient> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? status,
        string? episode,
        Guid? clinicianId,
        Guid? assignedUserId,
        string sortBy,
        bool sortDescending,
        CancellationToken cancellationToken)
    {
        var query = _context.Patients
            .Include(x => x.Clinician)
            .Include(x => x.Coordinator)
            .Include(x => x.SecondaryCoordinator)
            .Include(x => x.BackupCoordinator)
            .Include(x => x.Referrals)
            .Include(x => x.ComplianceRecords)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.FirstName.Contains(term) ||
                (x.MiddleName != null && x.MiddleName.Contains(term)) ||
                x.LastName.Contains(term) ||
                x.MRN.Contains(term) ||
                (x.PrimaryDiagnosis != null && x.PrimaryDiagnosis.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<CCAP.Domain.Enums.PatientStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }
        else
        {
            // My Patients includes every open episode, including patients
            // temporarily in TIF. A discharge date alone is not a final outcome;
            // retain those patients here until FinalStatus is recorded.
            query = query.Where(x =>
                string.IsNullOrEmpty(x.FinalStatus) &&
                (x.DischargeDate.HasValue ||
                 (x.Status != CCAP.Domain.Enums.PatientStatus.Completed &&
                  x.Status != CCAP.Domain.Enums.PatientStatus.Cancelled &&
                  x.Status != CCAP.Domain.Enums.PatientStatus.Archived)));
        }

        if (clinicianId.HasValue && clinicianId.Value != Guid.Empty)
            query = query.Where(x => x.ClinicianId == clinicianId.Value);

        if (assignedUserId.HasValue && assignedUserId.Value != Guid.Empty)
            query = query.Where(x => x.CoordinatorId == assignedUserId.Value
                || x.SecondaryCoordinatorId == assignedUserId.Value
                || x.BackupCoordinatorId == assignedUserId.Value);

        var orderedQuery = sortBy.ToLowerInvariant() switch
        {
            "referraldate" or "dateadded" => sortDescending
                ? query.OrderByDescending(x => x.Referrals.Select(referral => (DateTime?)referral.ReferralDate).Max()).ThenBy(x => x.PatientId)
                : query.OrderBy(x => x.Referrals.Select(referral => (DateTime?)referral.ReferralDate).Max()).ThenBy(x => x.PatientId),
            "mrn" => sortDescending ? query.OrderByDescending(x => x.MRN) : query.OrderBy(x => x.MRN),
            "status" => sortDescending ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            "diagnosis" => sortDescending ? query.OrderByDescending(x => x.PrimaryDiagnosis) : query.OrderBy(x => x.PrimaryDiagnosis),
            "clinician" => sortDescending ? query.OrderByDescending(x => x.Clinician!.LastName).ThenByDescending(x => x.Clinician!.FirstName) : query.OrderBy(x => x.Clinician!.LastName).ThenBy(x => x.Clinician!.FirstName),
            _ => sortDescending ? query.OrderByDescending(x => x.LastName).ThenByDescending(x => x.FirstName) : query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
        };

        if (!string.IsNullOrWhiteSpace(episode))
        {
            // Episode depends on the latest recertification stored in workflow
            // JSON, so filter the already narrowed patient set before paging.
            var matchingPatients = (await orderedQuery.ToListAsync(cancellationToken))
                .Where(x => MatchesEpisode(x, episode.Trim()))
                .ToList();

            return (matchingPatients.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(), matchingPatients.Count);
        }

        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var items = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    private static bool MatchesEpisode(Patient patient, string episode)
    {
        var latestRecertDate = GetLatestRecertDate(patient);
        DateOnly? latestTifOrRocDate = new DateOnly?[] { patient.TifDate, patient.RocDate }.Max();
        var isRecert = latestRecertDate.HasValue &&
            (!latestTifOrRocDate.HasValue || latestRecertDate.Value > latestTifOrRocDate.Value);
        var isTif = patient.TifDate.HasValue && !patient.RocDate.HasValue;
        var isRoc = patient.RocDate.HasValue;

        if (string.Equals(episode, "RECERT", StringComparison.OrdinalIgnoreCase))
            return isRecert;
        if (isRecert)
            return false;

        if (string.Equals(episode, "TIF", StringComparison.OrdinalIgnoreCase))
            return isTif;
        if (string.Equals(episode, "ROC", StringComparison.OrdinalIgnoreCase))
            return isRoc;
        if (string.Equals(episode, "SOC", StringComparison.OrdinalIgnoreCase))
            return patient.Status == CCAP.Domain.Enums.PatientStatus.Active && !isRecert && !isTif && !isRoc;

        return false;
    }

    private static DateOnly? GetLatestRecertDate(Patient patient)
    {
        var dates = new List<DateOnly>();
        if (patient.RecertDate.HasValue)
            dates.Add(patient.RecertDate.Value);

        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(patient.RecertificationRecordsJson);
            if (document.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array)
            {
                foreach (var record in document.RootElement.EnumerateArray())
                {
                    foreach (var property in record.EnumerateObject())
                    {
                        if (string.Equals(property.Name, "ReceivedDate", StringComparison.OrdinalIgnoreCase) &&
                            property.Value.ValueKind == System.Text.Json.JsonValueKind.String &&
                            DateOnly.TryParse(property.Value.GetString(), out var receivedDate))
                        {
                            dates.Add(receivedDate);
                        }
                    }
                }
            }
        }
        catch (System.Text.Json.JsonException)
        {
            // Keep the legacy single-date value if a historical JSON payload is invalid.
        }

        return dates.Count == 0 ? null : dates.Max();
    }

    public Task<List<Patient>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return _context.Patients

            .Include(x => x.Clinician)

            .AsNoTracking()

            .OrderBy(x => x.LastName)

            .ThenBy(x => x.FirstName)

            .ToListAsync(cancellationToken);
    }


    public Task<Patient?> GetByMrnAsync(
        string mrn,
        CancellationToken cancellationToken)
    {
        return _context.Patients

            .FirstOrDefaultAsync(
                x => x.MRN == mrn.Trim(),
                cancellationToken);
    }


    public Task AddAsync(
        Patient patient,
        CancellationToken cancellationToken)
    {
        return _context.Patients
            .AddAsync(
                patient,
                cancellationToken)
            .AsTask();
    }


    public void Update(
        Patient patient)
    {
        _context.Patients.Update(patient);
    }
}
