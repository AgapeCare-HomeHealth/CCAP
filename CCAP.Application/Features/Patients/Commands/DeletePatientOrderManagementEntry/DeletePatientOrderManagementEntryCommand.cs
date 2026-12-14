using MediatR;

namespace CCAP.Application.Features.Patients.Commands.DeletePatientOrderManagementEntry;

public sealed record DeletePatientOrderManagementEntryCommand(
    Guid PatientId,
    Guid EntryId,
    Guid DeletedByUserId) : IRequest;
