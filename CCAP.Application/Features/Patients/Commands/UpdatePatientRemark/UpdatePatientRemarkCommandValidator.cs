using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientRemark;

public sealed class UpdatePatientRemarkCommandValidator
    : IRequestValidator<UpdatePatientRemarkCommand>
{
    public void Validate(UpdatePatientRemarkCommand request)
    {
        if (request.PatientId == Guid.Empty)
            throw new ArgumentException("Patient ID is required.");

        if (request.UpdatedByUserId == Guid.Empty)
            throw new ArgumentException("The user saving the remark is required.");
    }
}
