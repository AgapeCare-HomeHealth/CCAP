using CCAP.Application.Common.Validation;
using CCAP.Application.Features.Patients.OrderManagement;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientOrderManagementEntry;

public sealed class UpdatePatientOrderManagementEntryCommandValidator : IRequestValidator<UpdatePatientOrderManagementEntryCommand>
{
    public void Validate(UpdatePatientOrderManagementEntryCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.EntryId == Guid.Empty) throw new ArgumentException("Order entry ID is required.");
        if (request.UpdatedByUserId == Guid.Empty) throw new ArgumentException("Updated by user ID is required.");
        PatientOrderManagementCommandRules.ValidateFields(
            request.PatientName, request.ActivityType, request.OrderDate, request.Label, request.DueDate, request.Status);
    }
}
