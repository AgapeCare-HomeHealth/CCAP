using CCAP.Application.Common.Validation;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientServiceOrder;

public sealed class DeletePatientServiceOrderCommandValidator : IRequestValidator<DeletePatientServiceOrderCommand>
{
    public void Validate(DeletePatientServiceOrderCommand request)
    {
        if (request.PatientId == Guid.Empty) throw new ArgumentException("Patient ID is required.");
        if (request.OrderId == Guid.Empty) throw new ArgumentException("Service order ID is required.");
        if (request.DeletedByUserId == Guid.Empty) throw new ArgumentException("Deleted by user ID is required.");
    }
}
