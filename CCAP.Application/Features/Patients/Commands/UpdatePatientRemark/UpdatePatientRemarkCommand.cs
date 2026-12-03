using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientRemark;

public sealed record UpdatePatientRemarkCommand(
    Guid PatientId,
    string? Remark,
    Guid UpdatedByUserId) : IRequest;
