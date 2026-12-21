using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientCareLog;

public sealed record DeletePatientCareLogCommand(
    Guid PatientId,
    Guid CareLogId,
    Guid DeletedByUserId) : IRequest;
