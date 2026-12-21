using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatient;

public sealed record DeletePatientCommand(Guid PatientId) : IRequest;
