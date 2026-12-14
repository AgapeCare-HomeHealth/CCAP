using CCAP.Application.Common.Validation;
using CCAP.Application.Features.Patients.OrderManagement;

namespace CCAP.Application.Features.Patients.Commands.CreatePatientOrderManagementEntry;

public sealed class CreatePatientOrderManagementEntryCommandValidator : IRequestValidator<CreatePatientOrderManagementEntryCommand>
{
    public void Validate(CreatePatientOrderManagementEntryCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.CreatedByUserId == Guid.Empty) throw new ArgumentException("Created by user ID is required.");
        PatientOrderManagementCommandRules.ValidateFields(
            request.PatientName, request.ActivityType, request.OrderDate, request.Label, request.DueDate, request.Status);
    }
}
