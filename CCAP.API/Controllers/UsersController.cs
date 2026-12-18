using CCAP.API.Authorization;
using CCAP.Application.Features.Users.Commands.ActivateUser;
using CCAP.Application.Features.Users.Commands.CreateUser;
using CCAP.Application.Features.Users.Commands.DeactivateUser;
using CCAP.Application.Features.Users.Commands.DeleteUser;
using CCAP.Application.Features.Users.Commands.UpdateUser;
using CCAP.Application.Features.Users.Queries.GetUserById;
using CCAP.Application.Features.Users.Queries.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using CCAP.Infrastructure.Persistence;
using CCAP.Application.Abstractions.Identity;
using System.Security.Claims;
using System.Security.Cryptography;

namespace CCAP.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly ISender _sender;
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    public UsersController(ISender sender, AppDbContext db, IPasswordHasher passwordHasher)
    { _sender = sender; _db = db; _passwordHasher = passwordHasher; }

    [HttpGet]
    [Authorize(Policy = PermissionPolicies.UsersView)]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetUsersQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.UsersView)]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("coordinator-options")]
    [Authorize(Policy = PermissionPolicies.PatientsManageAll)]
    public async Task<IActionResult> GetCoordinatorOptions(CancellationToken cancellationToken)
    {
        var coordinators = await _db.ApplicationUsers.AsNoTracking()
            .Include(user => user.Role)
            .Where(user => user.IsActive && user.Role.RoleName == "Care Coordinator")
            .OrderBy(user => user.LastName).ThenBy(user => user.FirstName)
            .Select(user => new
            {
                user.UserId,
                user.EmployeeNo,
                user.FirstName,
                user.LastName,
                user.Email,
                user.MobileNo,
                user.RoleId,
                user.DisciplineId,
                Role = user.Role.RoleName,
                Discipline = user.Discipline == null ? string.Empty : user.Discipline.Name,
                user.IsActive
            }).ToListAsync(cancellationToken);
        return Ok(coordinators);
    }

    [HttpPost]
    [Authorize(Policy = PermissionPolicies.UsersManage)]
    public async Task<IActionResult> CreateUser(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetUser), new { id = result.UserId }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.UsersManage)]
    public async Task<IActionResult> UpdateUser(
        Guid id,
        UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.UserId)
            return BadRequest("Route ID and command UserId do not match.");

        await _sender.Send(command, cancellationToken);
        return NoContent();
    }


    [HttpPost("{id:guid}/temporary-password")]
    [Authorize(Policy = PermissionPolicies.UsersManage)]
    public async Task<IActionResult> GenerateTemporaryPassword(Guid id, CancellationToken cancellationToken)
    {
        var user = await _db.ApplicationUsers.FirstOrDefaultAsync(x => x.UserId == id, cancellationToken);
        if (user is null) return NotFound();
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%";
        var bytes = RandomNumberGenerator.GetBytes(14);
        var password = new string(bytes.Select(b => alphabet[b % alphabet.Length]).ToArray());
        user.SetPasswordHash(_passwordHasher.HashPassword(user, password));
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new { TemporaryPassword = password });
    }

    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
            return BadRequest("New password must be at least 8 characters.");
        var user = await _db.ApplicationUsers.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        if (user is null) return NotFound();
        if (!_passwordHasher.VerifyPassword(user, user.PasswordHash, request.CurrentPassword))
            return BadRequest("Current password is incorrect.");
        user.SetPasswordHash(_passwordHasher.HashPassword(user, request.NewPassword));
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionPolicies.UsersDelete)]
    public async Task<IActionResult> DeleteUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteUserCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Policy = PermissionPolicies.UsersManage)]
    public async Task<IActionResult> ActivateUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new ActivateUserCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Policy = PermissionPolicies.UsersManage)]
    public async Task<IActionResult> DeactivateUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateUserCommand(id), cancellationToken);
        return NoContent();
    }
}
