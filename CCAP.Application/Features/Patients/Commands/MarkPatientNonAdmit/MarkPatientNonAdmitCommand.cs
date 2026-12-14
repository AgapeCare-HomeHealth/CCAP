using MediatR;

namespace CCAP.Application.Features.Patients.Commands.MarkPatientNonAdmit;

public sealed record MarkPatientNonAdmitCommand(
    Guid PatientId,
    Guid FinalizedByUserId) : IRequest;
