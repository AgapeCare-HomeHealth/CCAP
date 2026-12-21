using CCAP.Web.Common.Models;
using CCAP.Web.Features.Authentication.Services;
using CCAP.Web.Features.MockData;
using CCAP.Web.Features.Patients.Models;

namespace CCAP.Web.Features.Patients.Services;

public sealed class PatientService
{
    private readonly CcapApiClient _api;
    private readonly MockDataStore _mock;
    private readonly MockDataOptions _options;

    public PatientService(CcapApiClient api, MockDataStore mock, MockDataOptions options)
    {
        _api = api; _mock = mock; _options = options;
    }

    public async Task<PagedResult<PatientListItem>> GetPatientsAsync(
        int pageNumber = 1, int pageSize = 20, PatientListQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new();
        if (_options.Enabled)
        {
            var all = _mock.Patients.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                all = all.Where(x => x.Name.Contains(s, StringComparison.OrdinalIgnoreCase) || x.MRN.Contains(s, StringComparison.OrdinalIgnoreCase) || x.PrimaryDiagnosis.Contains(s, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrWhiteSpace(query.Status)) all = all.Where(x => string.Equals(x.Status, query.Status, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(query.Episode)) all = all.Where(x => string.Equals(x.Episode, query.Episode, StringComparison.OrdinalIgnoreCase));
            if (query.ClinicianId.HasValue) all = all.Where(x => x.AssignedClinicianId == query.ClinicianId);
            all = Sort(all, query.SortBy, query.SortDescending);
            var total = all.Count();
            return new PagedResult<PatientListItem> { Items = all.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(), PageNumber = pageNumber, PageSize = pageSize, TotalCount = total, TotalPages = (int)Math.Ceiling(total / (double)pageSize) };
        }

        var url = $"api/patients?pageNumber={pageNumber}&pageSize={pageSize}&sortBy={Uri.EscapeDataString(query.SortBy)}&sortDescending={query.SortDescending.ToString().ToLowerInvariant()}";
        if (!string.IsNullOrWhiteSpace(query.Search)) url += $"&search={Uri.EscapeDataString(query.Search.Trim())}";
        if (!string.IsNullOrWhiteSpace(query.Status)) url += $"&status={Uri.EscapeDataString(query.Status.Trim())}";
        if (!string.IsNullOrWhiteSpace(query.Episode)) url += $"&episode={Uri.EscapeDataString(query.Episode.Trim())}";
        if (query.ClinicianId.HasValue) url += $"&clinicianId={query.ClinicianId.Value}";
        if (query.AssignedCoordinatorId.HasValue) url += $"&assignedCoordinatorId={query.AssignedCoordinatorId.Value}";
        return await _api.GetFromJsonAsync<PagedResult<PatientListItem>>(url, cancellationToken) ?? new();
    }

    public async Task<List<PatientListItem>> GetPatientsAsync(CancellationToken cancellationToken = default)
        => (await GetPatientsAsync(1, 100, new(), cancellationToken)).Items.ToList();

    public async Task UpdateRemarkAsync(
        Guid patientId,
        string? remark,
        CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
        {
            var patient = _mock.Patients.FirstOrDefault(item => item.PatientId == patientId)
                ?? throw new KeyNotFoundException("Patient not found.");

            patient.InternalNotes = string.IsNullOrWhiteSpace(remark) ? string.Empty : remark.Trim();
            return;
        }

        using var response = await _api.PutAsJsonAsync(
            $"api/patients/{patientId}/remark",
            new { Remark = remark },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task<List<PatientReminderModel>> GetRemindersAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
            return _mock.PatientReminders.Where(x => x.PatientId == patientId).Select(x => new PatientReminderModel
            {
                PatientReminderId = x.PatientReminderId, PatientId = x.PatientId, PatientName = x.PatientName,
                Title = x.Title, DueDate = x.DueDate, Status = x.Status, AssignedTo = x.AssignedTo,
                AssignedToUserId = x.AssignedToUserId
            }).ToList();
        return await _api.GetFromJsonAsync<List<PatientReminderModel>>($"api/patients/{patientId}/reminders", cancellationToken) ?? [];
    }

    public async Task<Guid> AddReminderAsync(Guid patientId, string title, DateOnly dueDate, Guid assignedToUserId = default, CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
        {
            var patient = _mock.Patients.FirstOrDefault(x => x.PatientId == patientId) ?? throw new KeyNotFoundException("Patient not found.");
            var mockReminder = new CCAP.Web.Features.Dashboard.Models.PatientReminderModel
            {
                PatientReminderId = Guid.NewGuid(), PatientId = patientId, PatientName = patient.Name,
                Title = title.Trim(), DueDate = dueDate, Status = "Pending", AssignedTo = "You", AssignedToUserId = assignedToUserId
            };
            _mock.PatientReminders.Add(mockReminder);
            return mockReminder.PatientReminderId;
        }
        using var response = await _api.PostAsJsonAsync($"api/patients/{patientId}/reminders", new { Title = title, DueDate = dueDate }, cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CreatedReminderResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The reminder was saved but the server did not return its ID.");
        return result.PatientReminderId;
    }

    public async Task SetReminderStatusAsync(Guid reminderId, string status, CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
        {
            var reminder = _mock.PatientReminders.FirstOrDefault(x => x.PatientReminderId == reminderId) ?? throw new KeyNotFoundException("Reminder not found.");
            reminder.Status = status;
            return;
        }
        using var response = await _api.PutAsJsonAsync($"api/patients/reminders/{reminderId}/status", new { Status = status }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateReminderAsync(Guid reminderId, string title, DateOnly dueDate, CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
        {
            var reminder = _mock.PatientReminders.FirstOrDefault(x => x.PatientReminderId == reminderId) ?? throw new KeyNotFoundException("Reminder not found.");
            reminder.Title = title.Trim();
            reminder.DueDate = dueDate;
            return;
        }
        using var response = await _api.PutAsJsonAsync($"api/patients/reminders/{reminderId}", new { Title = title, DueDate = dueDate }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteReminderAsync(Guid reminderId, CancellationToken cancellationToken = default)
    {
        if (_options.Enabled)
        {
            var reminder = _mock.PatientReminders.FirstOrDefault(x => x.PatientReminderId == reminderId) ?? throw new KeyNotFoundException("Reminder not found.");
            reminder.Status = "Deleted";
            return;
        }
        using var response = await _api.DeleteAsync($"api/patients/reminders/{reminderId}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static IEnumerable<PatientListItem> Sort(IEnumerable<PatientListItem> source, string by, bool desc)
    {
        Func<PatientListItem, object?> key = by.ToLowerInvariant() switch { "mrn" => x => x.MRN, "status" => x => x.Status, "diagnosis" => x => x.PrimaryDiagnosis, "clinician" => x => x.AssignedClinician, _ => x => x.Name };
        return desc ? source.OrderByDescending(key) : source.OrderBy(key);
    }

    private sealed record CreatedReminderResponse(Guid PatientReminderId);
}
