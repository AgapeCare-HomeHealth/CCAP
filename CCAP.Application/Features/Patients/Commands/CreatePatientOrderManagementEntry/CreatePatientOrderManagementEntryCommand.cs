using MediatR;

namespace CCAP.Application.Features.Patients.Commands.CreatePatientOrderManagementEntry;

public sealed record CreatePatientOrderManagementEntryCommand(
    Guid PatientId,
    Guid CreatedByUserId,
    string PatientName,
    string ActivityType,
    DateOnly OrderDate,
    string Label,
    DateOnly DueDate,
    string Status) : IRequest<Guid>;
