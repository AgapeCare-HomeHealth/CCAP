using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.MarkPatientNonAdmit;

public sealed class MarkPatientNonAdmitCommandValidator : IRequestValidator<MarkPatientNonAdmitCommand>
{
    public void Validate(MarkPatientNonAdmitCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.FinalizedByUserId == Guid.Empty) throw new ArgumentException("Finalized by user ID is required.");
    }
}
