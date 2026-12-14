using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientOrderManagementEntry;

public sealed class DeletePatientOrderManagementEntryCommandValidator : IRequestValidator<DeletePatientOrderManagementEntryCommand>
{
    public void Validate(DeletePatientOrderManagementEntryCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.EntryId == Guid.Empty) throw new ArgumentException("Order entry ID is required.");
        if (request.DeletedByUserId == Guid.Empty) throw new ArgumentException("Deleted by user ID is required.");
    }
}
