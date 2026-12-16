using CCAP.Application.Abstractions.Persistence;
using CCAP.Application.Features.Patients;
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

    public Task<Patient?> GetByIdForNonAdmitAsync(
        Guid patientId,
        CancellationToken cancellationToken) =>
        _context.Patients.FirstOrDefaultAsync(
            patient => patient.PatientId == patientId,
            cancellationToken);

    public Task<Patient?> GetByIdForDeletionAsync(
        Guid patientId,
        CancellationToken cancellationToken) =>
        _context.Patients
            .Include(patient => patient.Referrals)
            .FirstOrDefaultAsync(
                patient => patient.PatientId == patientId,
                cancellationToken);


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

        if (string.Equals(status, "Archived", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.Status == CCAP.Domain.Enums.PatientStatus.Archived);
        }
        else if (string.Equals(status, "Discharged", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x =>
                string.IsNullOrEmpty(x.FinalStatus) &&
                x.DischargeDate.HasValue &&
                x.Status != CCAP.Domain.Enums.PatientStatus.Completed &&
                x.Status != CCAP.Domain.Enums.PatientStatus.Cancelled &&
                x.Status != CCAP.Domain.Enums.PatientStatus.Archived);
        }
        else if (!string.IsNullOrWhiteSpace(status) &&
                 Enum.TryParse<CCAP.Domain.Enums.PatientStatus>(status, true, out var parsedStatus) &&
                 parsedStatus is not (CCAP.Domain.Enums.PatientStatus.Completed or CCAP.Domain.Enums.PatientStatus.Cancelled or CCAP.Domain.Enums.PatientStatus.Archived))
        {
            query = query.Where(x =>
                x.Status == parsedStatus &&
                string.IsNullOrEmpty(x.FinalStatus) &&
                !x.DischargeDate.HasValue);
        }
        else if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(_ => false);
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
        => string.Equals(
            CCAP.Application.Features.Patients.PatientWorkflowStageRules.GetMilestone(patient),
            episode,
            StringComparison.OrdinalIgnoreCase);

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

    public void RemoveForDeletion(Patient patient)
    {
        // Referral.Patient is configured with Restrict, so remove referrals
        // explicitly before deleting the patient.
        _context.Referrals.RemoveRange(patient.Referrals);
        _context.Patients.Remove(patient);
    }
}
