using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientCareLog;

public sealed class UpdatePatientCareLogCommandValidator : IRequestValidator<UpdatePatientCareLogCommand>
{
    public void Validate(UpdatePatientCareLogCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.CareLogId == Guid.Empty) throw new ArgumentException("Care log ID is required.");
        if (request.UpdatedByUserId == Guid.Empty) throw new ArgumentException("Updated by user ID is required.");
        if (string.IsNullOrWhiteSpace(request.Item)) throw new ArgumentException("Item / Description is required.");
    }
}
