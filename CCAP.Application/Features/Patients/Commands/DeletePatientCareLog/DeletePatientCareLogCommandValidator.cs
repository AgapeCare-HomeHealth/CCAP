using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientCareLog;

public sealed class DeletePatientCareLogCommandValidator : IRequestValidator<DeletePatientCareLogCommand>
{
    public void Validate(DeletePatientCareLogCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.CareLogId == Guid.Empty) throw new ArgumentException("Care log ID is required.");
        if (request.DeletedByUserId == Guid.Empty) throw new ArgumentException("Deleted by user ID is required.");
    }
}
