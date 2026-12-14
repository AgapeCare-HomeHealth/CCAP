using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientServiceOrder;

public sealed record DeletePatientServiceOrderCommand(
    Guid PatientId,
    Guid OrderId,
    Guid DeletedByUserId) : IRequest;
