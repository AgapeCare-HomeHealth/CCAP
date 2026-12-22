using CCAP.API.Authorization;
using CCAP.API.Contracts.Patients;
using CCAP.Application.Features.Patients.Commands.AddCallNote;
using CCAP.Application.Features.Patients.Commands.AddServiceOrder;
using CCAP.Application.Features.Patients.Commands.AddCareLog;
using CCAP.Application.Features.Patients.Commands.ArchivePatient;
using CCAP.Application.Features.Patients.Commands.DeletePatient;
using CCAP.Application.Features.Patients.Commands.DeletePatientCareLog;
using CCAP.Application.Features.Patients.Commands.CreatePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.UpdatePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.DeletePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.DeletePatientServiceOrder;
using CCAP.Application.Features.Patients.Commands.MarkPatientNonAdmit;
using CCAP.Application.Features.Patients.Commands.CompleteCare;
using CCAP.Application.Features.Patients.Commands.CompleteSoc;
using CCAP.Application.Features.Patients.Commands.ScheduleSoc;
using CCAP.Application.Features.Patients.Commands.UpdateInsurance;
using CCAP.Application.Features.Patients.Commands.CompleteInsuranceVerification;
using CCAP.Application.Features.Patients.Commands.UpdatePatient;
using CCAP.Application.Features.Patients.Commands.UpdatePatientCareLog;
using CCAP.Application.Features.Patients.Commands.UpdatePatientRemark;
using CCAP.Application.Features.Patients.Commands.CreatePatientReminder;
using CCAP.Application.Features.Patients.Commands.SetPatientReminderStatus;
using CCAP.Application.Features.Patients.Commands.UpdatePatientReminder;
using CCAP.Application.Features.Patients.Commands.DeletePatientReminder;
using CCAP.Application.Features.Patients.Queries.GetPatientReminders;
using CCAP.Application.Features.Patients.Commands.UpdateWorkflowDetails;
using CCAP.Application.Features.Patients.Queries.GetPatientCareManagement;
using CCAP.Application.Features.Patients.Queries.GetPatientAuditLog;
using CCAP.Application.Features.Patients.Queries.GetPatients;
using CCAP.Application.Features.Patients.Queries.GetPatientWorkflow;
using CCAP.Application.Features.Patients.Queries.GetServiceTypes;
using CCAP.Application.Features.Patients.Commands.CompleteCompliance;
using CCAP.Application.Features.Patients.Commands.UnmarkCompliance;
using CCAP.Application.Features.Patients.Commands.SetComplianceStatus;
using CCAP.Application.Features.Patients.Commands.CompleteTask;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CCAP.Infrastructure.Persistence;
using System.Security.Claims;

namespace CCAP.API.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize]
public sealed class PatientsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly AppDbContext _db;

    public PatientsController(ISender sender, AppDbContext db)
    {
        _sender = sender;
        _db = db;
    }

    // The JWT normally contains the database UserId. If the database was reseeded
    // and the browser is holding an old token, resolve the current user by email
    // instead of attempting to write an invalid audit-log foreign key.
    private async Task<Guid?> ResolveCurrentUserIdAsync(CancellationToken cancellationToken)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(idClaim, out var claimedId) &&
            await _db.ApplicationUsers.AsNoTracking()
                .AnyAsync(u => u.UserId == claimedId, cancellationToken))
            return claimedId;

        var email = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email);

        if (string.IsNullOrWhiteSpace(email))
            return null;

        return await _db.ApplicationUsers.AsNoTracking()
            .Where(u => u.Email == email.Trim().ToLower())
            .Select(u => (Guid?)u.UserId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<bool> CanAccessPatientAsync(Guid patientId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Administrator") ||
            User.HasClaim("permission", PermissionPolicies.PatientsViewAll) ||
            User.HasClaim("permission", PermissionPolicies.PatientsManageAll))
            return true;

        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue)
            return false;

        return await _db.Patients.AsNoTracking().AnyAsync(p =>
            p.PatientId == patientId &&
            (p.CoordinatorId == userId.Value
             || p.SecondaryCoordinatorId == userId.Value
             || p.BackupCoordinatorId == userId.Value), cancellationToken);
    }

    [HttpGet]
    [Authorize(Policy = PermissionPolicies.PatientsView)]
    public async Task<IActionResult> GetPatients(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] Guid? clinicianId = null,
        [FromQuery] string sortBy = "ReferralDate",
        [FromQuery] bool sortDescending = true,
        [FromQuery] Guid? assignedCoordinatorId = null,
        [FromQuery] string? episode = null,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(status, "Archived", StringComparison.OrdinalIgnoreCase) &&
            !User.HasClaim("permission", PermissionPolicies.PatientsArchivedView) &&
            !User.IsInRole("Administrator"))
            return Forbid();

        var currentUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!User.IsInRole("Administrator") && !User.HasClaim("permission", PermissionPolicies.PatientsViewAll) && !currentUserId.HasValue)
            return Unauthorized();

        var canViewAll = User.IsInRole("Administrator") || User.HasClaim("permission", PermissionPolicies.PatientsViewAll);
        var assignedUserId = canViewAll ? assignedCoordinatorId : currentUserId;

        return Ok(await _sender.Send(
            new GetPatientsQuery(pageNumber, pageSize, search, status, clinicianId,
                assignedUserId, sortBy, sortDescending, episode),
            cancellationToken));
    }

    [HttpGet("service-types")]
    [Authorize(Policy = PermissionPolicies.PatientsView)]
    public async Task<IActionResult> GetServiceTypes(
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(
            new GetServiceTypesQuery(),
            cancellationToken));

    // NEW
    [HttpGet("{patientId:guid}/workflow")]
    [Authorize(Policy = PermissionPolicies.PatientsView)]
    public async Task<IActionResult> GetWorkflow(
    Guid patientId,
    CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();

        var result = await _sender.Send(
            new GetPatientWorkflowQuery(patientId),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }


    [HttpGet("{patientId:guid}/audit-log")]
    [Authorize(Policy = PermissionPolicies.PatientsAuditView)]
    public async Task<IActionResult> GetAuditLog(Guid patientId, CancellationToken cancellationToken) => Ok(await _sender.Send(new GetPatientAuditLogQuery(patientId), cancellationToken));

    [HttpPost("{patientId:guid}/call-notes")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> AddCallNote(
        Guid patientId,
        AddCallNoteCommand command,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        if (patientId != command.PatientId)
            return BadRequest("Route ID and command PatientId do not match.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();

        var id = await _sender.Send(new AddCallNoteCommand(
            command.PatientId, currentUserId, command.ContactType, command.Method,
            command.Subject, command.Notes, command.Outcome), cancellationToken);

        return Ok(new { CallNoteId = id });
    }

    [HttpPost("{patientId:guid}/care-logs")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> AddCareLog(Guid patientId, AddCareLogCommand command, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        if (patientId != command.PatientId) return BadRequest("Route ID and command PatientId do not match.");
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();
        var id = await _sender.Send(new AddCareLogCommand(command.PatientId, command.LogType, command.Item, command.Quantity, command.Unit, command.Notes, command.Status, currentUserId), cancellationToken);
        return Ok(new { PatientCareLogId = id });
    }

    [HttpPut("{patientId:guid}/care-logs/{logId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdateCareLog(Guid patientId, Guid logId, UpdatePatientCareLogRequest request, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();
        try
        {
            await _sender.Send(new UpdatePatientCareLogCommand(
                patientId, logId, currentUserId, request.Item, request.Quantity, request.Unit, request.Notes, request.Status),
                cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{patientId:guid}/care-logs/{logId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientRecordsDelete)]
    public async Task<IActionResult> DeleteCareLog(Guid patientId, Guid logId, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();
        try
        {
            await _sender.Send(new DeletePatientCareLogCommand(patientId, logId, currentUserId), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{patientId:guid}/order-management")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CreateOrderManagementEntry(
        Guid patientId,
        PatientOrderManagementEntryRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var currentUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!currentUserId.HasValue) return Unauthorized();
        try
        {
            var id = await _sender.Send(new CreatePatientOrderManagementEntryCommand(
                patientId, currentUserId.Value, request.PatientName, request.ActivityType,
                request.OrderDate, request.Label, request.DueDate, request.Status), cancellationToken);
            return Ok(new { PatientOrderManagementEntryId = id });
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{patientId:guid}/order-management/{entryId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdateOrderManagementEntry(
        Guid patientId,
        Guid entryId,
        PatientOrderManagementEntryRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var currentUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!currentUserId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new UpdatePatientOrderManagementEntryCommand(
                patientId, entryId, currentUserId.Value, request.PatientName, request.ActivityType,
                request.OrderDate, request.Label, request.DueDate, request.Status), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{patientId:guid}/order-management/{entryId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientRecordsDelete)]
    public async Task<IActionResult> DeleteOrderManagementEntry(
        Guid patientId,
        Guid entryId,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var currentUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!currentUserId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new DeletePatientOrderManagementEntryCommand(patientId, entryId, currentUserId.Value), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{patientId:guid}/service-orders")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> AddServiceOrder(Guid patientId, AddServiceOrderCommand command, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        if (patientId != command.PatientId) return BadRequest("Route ID and command PatientId do not match.");
        var resolvedUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!resolvedUserId.HasValue) return Unauthorized();
        try
        {
            var id = await _sender.Send(new AddServiceOrderCommand(command.PatientId, command.ServiceTypeId, command.Frequency, command.Duration, command.IsPrimaryDiscipline, resolvedUserId.Value), cancellationToken);
            return Ok(new { PatientServiceOrderId = id });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "A discipline order for this patient could not be saved because it conflicts with an existing order. Refresh the patient profile and review the current discipline orders." });
        }
    }

    [HttpDelete("{patientId:guid}/service-orders/{orderId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientRecordsDelete)]
    public async Task<IActionResult> DeleteServiceOrder(Guid patientId, Guid orderId, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();

        try
        {
            await _sender.Send(new DeletePatientServiceOrderCommand(patientId, orderId, currentUserId), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{patientId:guid}/complete-care")]
    [Authorize(Policy = PermissionPolicies.PatientsCloseEpisode)]
    public async Task<IActionResult> CompleteCare(
        Guid patientId,
        CompleteCareCommand command,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        if (patientId != command.PatientId)
            return BadRequest("Route ID and command PatientId do not match.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId))
            return Unauthorized();

        await _sender.Send(
            new CompleteCareCommand(
                command.PatientId,
                command.FinalStatus,
                currentUserId,
                command.OutcomeDate,
                command.TransferDestination,
                command.TransferReason,
                command.DischargeFeedback),
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{patientId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdatePatient(
        Guid patientId,
        [FromBody] UpdatePatientRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();

        var canManageAll = User.IsInRole("Administrator") ||
            User.HasClaim("permission", PermissionPolicies.PatientsManageAll);
        if (canManageAll)
        {
            var coordinatorIds = new[] { request.PrimaryCoordinatorId, request.SecondaryCoordinatorId, request.BackupCoordinatorId }
                .Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToArray();
            var validCount = await _db.ApplicationUsers.Include(u => u.Role)
                .CountAsync(u => coordinatorIds.Contains(u.UserId) && u.IsActive && u.Role.RoleName == "Care Coordinator", cancellationToken);
            if (validCount != coordinatorIds.Length)
                return BadRequest("Primary, Secondary, and Backup CC assignments must be active Care Coordinators.");
            if (request.PrimaryCoordinatorId.HasValue && request.PrimaryCoordinatorId == request.SecondaryCoordinatorId)
                return BadRequest("Primary and Secondary CC must be different users.");
            if (request.BackupCoordinatorId.HasValue && (request.BackupCoordinatorId == request.PrimaryCoordinatorId || request.BackupCoordinatorId == request.SecondaryCoordinatorId))
                return BadRequest("Backup CC must be different from Primary and Secondary CC.");
        }

        await _sender.Send(
            new UpdatePatientCommand(patientId, request.MRN, request.FirstName, request.MiddleName, request.LastName, request.SocDate,
                request.DateOfBirth, request.Gender, request.PrimaryPhone, request.AlternatePhone, request.StreetAddress,
                request.City, request.State, request.ZipCode, request.EmergencyContactName, request.EmergencyContactRelationship,
                request.EmergencyContactPhone, request.EmergencyContactsJson, request.ReferralDate, request.ReferralType, request.ReferralSource,
                request.ReferralChannel, request.Priority, request.ReferringPhysician, request.PhysicianPhone,
                request.PhysicianFax, request.PhysicianNpi, request.PcosRegistered, request.PrimaryDiagnosis,
                request.SecondaryDiagnosis, request.ReferralNotes, request.VisitPriority, request.CaseStatus,
                request.InternalNotes, request.PrimaryCoordinatorId, request.SecondaryCoordinatorId, request.BackupCoordinatorId, canManageAll, currentUserId), cancellationToken);
        return NoContent();
    }

    [HttpPut("{patientId:guid}/remark")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdatePatientRemark(
        Guid patientId,
        [FromBody] UpdatePatientRemarkRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();

        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue)
            return Unauthorized();

        await _sender.Send(
            new UpdatePatientRemarkCommand(patientId, request.Remark, userId.Value),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("{patientId:guid}/reminders")]
    [Authorize(Policy = PermissionPolicies.PatientsView)]
    public async Task<IActionResult> GetPatientReminders(Guid patientId, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        var viewAll = User.IsInRole("Administrator") || User.IsInRole("Sub-Administrator");
        var reminders = await _sender.Send(new GetPatientRemindersQuery(patientId, userId.Value, viewAll), cancellationToken);
        return Ok(reminders);
    }

    [HttpPost("{patientId:guid}/reminders")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CreatePatientReminder(Guid patientId, [FromBody] CreatePatientReminderRequest request, CancellationToken cancellationToken)
    {
        if (!CanManagePatientReminders()) return Forbid();
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        try
        {
            var reminderId = await _sender.Send(new CreatePatientReminderCommand(patientId, userId.Value, request.Title, request.DueDate), cancellationToken);
            return Ok(new { PatientReminderId = reminderId });
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPut("reminders/{reminderId:guid}/status")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> SetPatientReminderStatus(Guid reminderId, [FromBody] SetPatientReminderStatusRequest request, CancellationToken cancellationToken)
    {
        if (!CanManagePatientReminders()) return Forbid();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new SetPatientReminderStatusCommand(reminderId, userId.Value, request.Status), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPut("reminders/{reminderId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdatePatientReminder(Guid reminderId, [FromBody] UpdatePatientReminderRequest request, CancellationToken cancellationToken)
    {
        if (!CanManagePatientReminders()) return Forbid();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new UpdatePatientReminderCommand(reminderId, userId.Value, request.Title, request.DueDate), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpDelete("reminders/{reminderId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> DeletePatientReminder(Guid reminderId, CancellationToken cancellationToken)
    {
        if (!CanManagePatientReminders()) return Forbid();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new DeletePatientReminderCommand(reminderId, userId.Value), cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    public sealed record CreatePatientReminderRequest(string Title, DateOnly DueDate);
    public sealed record SetPatientReminderStatusRequest(string Status);
    public sealed record UpdatePatientReminderRequest(string Title, DateOnly DueDate);

    private bool CanManagePatientReminders() =>
        User.IsInRole("Care Coordinator") || User.IsInRole("Administrator") || User.IsInRole("Sub-Administrator");

    [HttpPut("{patientId:guid}/workflow-details")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdateWorkflowDetails(Guid patientId, [FromBody] UpdateWorkflowDetailsRequest request, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();
        await _sender.Send(new UpdateWorkflowDetailsCommand(patientId, request.PreAuthDueDate, request.NumberOfVisits, request.CaseMixType, request.HospitalDcSummaryNotes, request.DmeMedSupplyNotes, request.SocFeedbackFromPatient, request.TifDate, request.RocDate, request.RecertDate, request.PcpPtNotified, request.DischargeDate, request.DischargeFeedback, request.TransferDestination, request.TransferDate, request.TransferReason, request.Section, currentUserId,
            request.RecertificationRecords?.Select(x => new RecertificationRecordCommandDto
            {
                Id = x.Id == Guid.Empty ? Guid.NewGuid() : x.Id,
                ReceivedDate = x.ReceivedDate,
                PcpPtNotified = x.PcpPtNotified,
                OngoingCareCaseMixType = x.OngoingCareCaseMixType,
                OngoingCareTifDate = x.OngoingCareTifDate,
                OngoingCareRocDate = x.OngoingCareRocDate,
                OngoingCareItems = x.OngoingCareItems?.Select(item => new RecertificationOngoingCareItemCommandDto
                {
                    RequirementCode = item.RequirementCode,
                    Status = item.Status
                }).ToList()
            }).ToList(), request.HighLevelOfCareSpecialNeeds), cancellationToken);
        return NoContent();
    }

    [HttpPost("{patientId:guid}/insurance/verify")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CompleteInsuranceVerification(Guid patientId, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var resolvedUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!resolvedUserId.HasValue)
            return Unauthorized(new { message = "Your login is no longer linked to an active CCAP user. Please sign out and sign in again." });

        await _sender.Send(new CompleteInsuranceVerificationCommand(patientId, resolvedUserId.Value), cancellationToken);
        return NoContent();
    }

    [HttpPut("{patientId:guid}/insurance")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UpdateInsurance(
    Guid patientId,
    [FromBody] UpdateInsuranceRequest request,
    CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        await _sender.Send(
            new UpdateInsuranceCommand(
                patientId,
                request.PrimaryInsurance,
                request.InsuranceMemberId,
                request.AuthorizationDate,
                request.ApprovedVisits,
                request.AuthorizationRequired),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{patientId:guid}/archive")]
    [Authorize(Policy = PermissionPolicies.PatientsArchive)]
    public async Task<IActionResult> Archive(
        Guid patientId,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId))
            return Unauthorized();

        await _sender.Send(
            new ArchivePatientCommand(patientId, currentUserId),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{patientId:guid}/non-admit")]
    [Authorize(Policy = PermissionPolicies.PatientsArchive)]
    public async Task<IActionResult> NonAdmit(Guid patientId, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken)) return NotFound();
        var userId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (!userId.HasValue) return Unauthorized();
        try
        {
            await _sender.Send(new MarkPatientNonAdmitCommand(patientId, userId.Value), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{patientId:guid}")]
    [Authorize(Policy = PermissionPolicies.PatientsDelete)]
    public async Task<IActionResult> DeletePatient(Guid patientId, CancellationToken cancellationToken)
    {
        try
        {
            await _sender.Send(new DeletePatientCommand(patientId), cancellationToken);
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("{patientId:guid}/care-management")]
    [Authorize(Policy = PermissionPolicies.PatientsView)]
    public async Task<IActionResult> GetCareManagement(
    Guid patientId,
    CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var result = await _sender.Send(
            new GetPatientCareManagementQuery(patientId),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("{patientId:guid}/soc/schedule")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> ScheduleSoc(
    Guid patientId,
    [FromBody] ScheduleSocRequest request,
    CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                userIdValue,
                out var currentUserId))
        {
            return Unauthorized();
        }


        await _sender.Send(
            new ScheduleSocCommand(
                patientId,
                request.SocDate,
                currentUserId),
            cancellationToken);


        return NoContent();
    }


    [HttpPost("{patientId:guid}/soc/complete")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CompleteSoc(
        Guid patientId,
        [FromBody] CompleteSocRequest request,
        CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(
                userIdValue,
                out var currentUserId))
        {
            return Unauthorized();
        }


        await _sender.Send(
            new CompleteSocCommand(
                patientId,
                currentUserId,
                request.Notes),
            cancellationToken);


        return NoContent();
    }

    

    [HttpPost("{patientId:guid}/compliance/{requirementCode}")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CompleteCompliance(
    Guid patientId,
    string requirementCode,
    CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var resolvedUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (resolvedUserId is null)
            return Unauthorized(new { message = "Your login is no longer linked to an active CCAP user. Please sign out and sign in again." });

        await _sender.Send(
            new CompleteComplianceCommand(
                patientId,
                requirementCode,
                resolvedUserId.Value),
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{patientId:guid}/compliance/{requirementCode}/status")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> SetComplianceStatus(Guid patientId, string requirementCode, [FromBody] SetComplianceStatusRequest request, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var resolvedUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (resolvedUserId is null) return Unauthorized(new { message = "Your login is no longer linked to an active CCAP user. Please sign out and sign in again." });
        await _sender.Send(new SetComplianceStatusCommand(patientId, requirementCode, request.Status, resolvedUserId.Value), cancellationToken);
        return NoContent();
    }

    public sealed record SetComplianceStatusRequest(string Status);

    [HttpPost("{patientId:guid}/compliance/{requirementCode}/unmark")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> UnmarkCompliance(Guid patientId, string requirementCode, CancellationToken cancellationToken)
    {
        if (!await CanAccessPatientAsync(patientId, cancellationToken))
            return NotFound();
        var resolvedUserId = await ResolveCurrentUserIdAsync(cancellationToken);
        if (resolvedUserId is null) return Unauthorized(new { message = "Your login is no longer linked to an active CCAP user. Please sign out and sign in again." });
        await _sender.Send(new UnmarkComplianceCommand(patientId, requirementCode, resolvedUserId.Value), cancellationToken);
        return NoContent();
    }

    [HttpPost("tasks/{taskId:guid}/complete")]
    [Authorize(Policy = PermissionPolicies.PatientsManage)]
    public async Task<IActionResult> CompleteTask(Guid taskId, CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var currentUserId)) return Unauthorized();
        await _sender.Send(new CompleteTaskCommand(taskId, currentUserId), cancellationToken);
        return NoContent();
    }

}
public sealed class UpdatePatientCareLogRequest { public string Item { get; set; } = ""; public decimal? Quantity { get; set; } public string? Unit { get; set; } public string? Notes { get; set; } public string? Status { get; set; } }

public sealed class PatientOrderManagementEntryRequest
{
    public string PatientName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
