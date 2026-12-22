using MediatR;

namespace CCAP.Application.Features.Patients.Commands.UpdatePatientOrderManagementEntry;

public sealed record UpdatePatientOrderManagementEntryCommand(
    Guid PatientId,
    Guid EntryId,
    Guid UpdatedByUserId,
    string PatientName,
    string ActivityType,
    DateOnly OrderDate,
    string Label,
    DateOnly DueDate,
    string Status) : IRequest;
