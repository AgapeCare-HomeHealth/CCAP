using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.DeletePatient;

public sealed class DeletePatientCommandValidator : IRequestValidator<DeletePatientCommand>
{
    public void Validate(DeletePatientCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
    }
}
