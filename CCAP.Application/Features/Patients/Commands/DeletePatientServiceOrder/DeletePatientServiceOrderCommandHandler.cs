using System.Text.Json;
using CCAP.Application.Abstractions.Persistence;
using CCAP.Domain.Entities;
using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientServiceOrder;

public sealed class DeletePatientServiceOrderCommandHandler : IRequestHandler<DeletePatientServiceOrderCommand>
{
    private readonly IServiceTypeRepository _serviceTypes;
    private readonly IPatientAuditLogRepository _auditLogs;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientServiceOrderCommandHandler(
        IServiceTypeRepository serviceTypes,
        IPatientAuditLogRepository auditLogs,
        IUnitOfWork unitOfWork)
    {
        _serviceTypes = serviceTypes;
        _auditLogs = auditLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeletePatientServiceOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _serviceTypes.GetOrderForDeletionAsync(
            request.PatientId,
            request.OrderId,
            cancellationToken)
            ?? throw new KeyNotFoundException("Service order not found.");

        await _auditLogs.AddAsync(
            new PatientAuditLog(
                request.PatientId,
                request.DeletedByUserId,
                "PatientServiceOrder",
                request.OrderId.ToString(),
                "DELETE",
                JsonSerializer.Serialize(new
                {
                    order.ServiceType.Name,
                    order.Status,
                    order.Frequency
                }),
                null,
                "Service order deleted."),
            cancellationToken);

        _serviceTypes.RemoveOrder(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
