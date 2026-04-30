using Gabriels.CRM.Domain.Entities.Payments;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Payments;

public sealed record GetAllActiveSubscriptionsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PaymentSubscription>>>;

public sealed class GetAllActiveSubscriptionsQueryHandler(IPaymentsRepository repository)
    : IRequestHandler<GetAllActiveSubscriptionsQuery, Result<IReadOnlyList<PaymentSubscription>>>
{
    public async Task<Result<IReadOnlyList<PaymentSubscription>>> Handle(GetAllActiveSubscriptionsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetAllActiveSubscriptionsAsync(query.IdWebsite, ct));
}

public sealed record GetPaymentMethodQuery(int IdWebsite) : IRequest<Result<PaymentMethod?>>;

public sealed class GetPaymentMethodQueryHandler(IPaymentsRepository repository)
    : IRequestHandler<GetPaymentMethodQuery, Result<PaymentMethod?>>
{
    public async Task<Result<PaymentMethod?>> Handle(GetPaymentMethodQuery query, CancellationToken ct)
        => Result.Success(await repository.GetPaymentMethodAsync(query.IdWebsite, ct));
}

public sealed record CheckPromoCodeQuery(string Code) : IRequest<Result<PromoCode?>>;

public sealed class CheckPromoCodeQueryHandler(IPaymentsRepository repository)
    : IRequestHandler<CheckPromoCodeQuery, Result<PromoCode?>>
{
    public async Task<Result<PromoCode?>> Handle(CheckPromoCodeQuery query, CancellationToken ct)
        => Result.Success(await repository.CheckPromoCodeAsync(query.Code, ct));
}

public sealed record GetCustomerPaymentProfilesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<CustomerPaymentProfile>>>;

public sealed class GetCustomerPaymentProfilesQueryHandler(IPaymentsRepository repository)
    : IRequestHandler<GetCustomerPaymentProfilesQuery, Result<IReadOnlyList<CustomerPaymentProfile>>>
{
    public async Task<Result<IReadOnlyList<CustomerPaymentProfile>>> Handle(GetCustomerPaymentProfilesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCustomerPaymentProfilesAsync(query.IdWebsite, ct));
}
