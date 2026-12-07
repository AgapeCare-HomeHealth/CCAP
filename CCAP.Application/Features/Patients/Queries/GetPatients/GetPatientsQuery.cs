using CCAP.Application.Common.Models;
using CCAP.Application.Features.Patients.DTOs;
using MediatR;

namespace CCAP.Application.Features.Patients.Queries.GetPatients;

public sealed record GetPatientsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    string? Status = null,
    Guid? ClinicianId = null,
    Guid? AssignedUserId = null,
    string SortBy = "ReferralDate",
    bool SortDescending = true,
    string? Episode = null) : IRequest<PagedResult<PatientListItemDto>>;
