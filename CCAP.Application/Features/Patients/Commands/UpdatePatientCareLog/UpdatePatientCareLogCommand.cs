using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientCareLog;

public sealed record UpdatePatientCareLogCommand(
    Guid PatientId,
    Guid CareLogId,
    Guid UpdatedByUserId,
    string Item,
    decimal? Quantity,
    string? Unit,
    string? Notes,
    string? Status) : IRequest;
