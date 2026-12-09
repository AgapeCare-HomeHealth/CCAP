using CCAP.Application.Abstractions.Persistence;
using MediatR;

namespace CCAP.Application.Features.Referrals.Commands.UpdateFirstMarketingCall;

public sealed class UpdateFirstMarketingCallCommandHandler
    : IRequestHandler<UpdateFirstMarketingCallCommand>
{
    private readonly IReferralTrackerRepository _referrals;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFirstMarketingCallCommandHandler(
        IReferralTrackerRepository referrals,
        IUnitOfWork unitOfWork)
    {
        _referrals = referrals;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UpdateFirstMarketingCallCommand request,
        CancellationToken cancellationToken)
    {
        var referral = await _referrals.GetByIdAsync(request.ReferralId, cancellationToken)
            ?? throw new KeyNotFoundException("Referral tracker entry was not found.");

        referral.UpdateFirstMarketingCall(request.FirstMarketingCall);
        _referrals.Update(referral);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
