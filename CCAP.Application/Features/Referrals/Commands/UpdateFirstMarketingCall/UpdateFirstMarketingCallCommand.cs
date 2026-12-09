using MediatR;

namespace CCAP.Application.Features.Referrals.Commands.UpdateFirstMarketingCall;

public sealed record UpdateFirstMarketingCallCommand(
    Guid ReferralId,
    string? FirstMarketingCall) : IRequest;
