using AuthorizeNet.Api.Contracts.V1;
using AuthorizeNet.Api.Controllers;
using AuthorizeNet.Api.Controllers.Bases;
using Gabriels.CRM.Domain.Entities.Payments;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Services;

public interface IAuthorizeNetService
{
    Task<string?> ChargeCardAsync(string cardNumber, string expiryDate, string cvv, decimal amount, string description, CancellationToken ct = default);
    Task<string?> CreateCustomerProfileAsync(string email, CancellationToken ct = default);
    Task<PrintOrderAmount> CalculatePrintOrderAmountAsync(int idPrintTemplate, int quantity, string? mailingListOption, int idWebsite, CancellationToken ct = default);
    Task ProcessPrintPaymentAsync(int idPrintOrder, decimal amount, string? customerProfileId, string? paymentProfileId, string? cardNumber, string? expiry, string? cvv, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerPaymentProfile>> GetCustomerPaymentProfilesAsync(int idWebsite, CancellationToken ct = default);
}

public sealed class AuthorizeNetService(IOptions<AuthorizeNetOptions> opts) : IAuthorizeNetService
{
    private merchantAuthenticationType CreateAuth() => new()
    {
        name = opts.Value.ApiLoginId,
        ItemElementName = ItemChoiceType.transactionKey,
        Item = opts.Value.TransactionKey
    };

    public Task<string?> ChargeCardAsync(
        string cardNumber, string expiryDate, string cvv,
        decimal amount, string description,
        CancellationToken ct = default)
    {
        ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment =
            AuthorizeNet.Environment.SANDBOX;

        var paymentType = new paymentType
        {
            Item = new creditCardType { cardNumber = cardNumber, expirationDate = expiryDate, cardCode = cvv }
        };
        var request = new createTransactionRequest
        {
            merchantAuthentication = CreateAuth(),
            refId = Guid.NewGuid().ToString("N")[..8],
            transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),
                amount = amount,
                payment = paymentType
            }
        };

        var controller = new createTransactionController(request);
        controller.Execute();
        var response = controller.GetApiResponse();
        return Task.FromResult<string?>(
            response?.messages.resultCode == messageTypeEnum.Ok &&
            response.transactionResponse?.messages?.Length > 0
                ? response.transactionResponse.transId
                : null);
    }

    public Task<string?> CreateCustomerProfileAsync(string email, CancellationToken ct = default)
    {
        ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment =
            AuthorizeNet.Environment.SANDBOX;

        var request = new createCustomerProfileRequest
        {
            merchantAuthentication = CreateAuth(),
            profile = new customerProfileType { email = email }
        };

        var controller = new createCustomerProfileController(request);
        controller.Execute();
        var response = controller.GetApiResponse();
        return Task.FromResult<string?>(
            response?.messages.resultCode == messageTypeEnum.Ok
                ? response.customerProfileId
                : null);
    }

    public Task<PrintOrderAmount> CalculatePrintOrderAmountAsync(int idPrintTemplate, int quantity, string? mailingListOption, int idWebsite, CancellationToken ct = default)
    {
        return Task.FromResult(new PrintOrderAmount { Amount = 0m });
    }

    public async Task ProcessPrintPaymentAsync(int idPrintOrder, decimal amount, string? customerProfileId, string? paymentProfileId, string? cardNumber, string? expiry, string? cvv, int idWebsite, CancellationToken ct = default)
    {
        if (customerProfileId != null && paymentProfileId != null)
        {
            await ChargeStoredProfileAsync(customerProfileId, paymentProfileId, amount, ct);
        }
        else if (cardNumber != null && expiry != null && cvv != null)
        {
            await ChargeCardAsync(cardNumber, expiry, cvv, amount, $"Print order {idPrintOrder}", ct);
        }
    }

    public Task<IReadOnlyList<CustomerPaymentProfile>> GetCustomerPaymentProfilesAsync(int idWebsite, CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyList<CustomerPaymentProfile>>(Array.Empty<CustomerPaymentProfile>());
    }

    private Task ChargeStoredProfileAsync(string customerProfileId, string paymentProfileId, decimal amount, CancellationToken ct)
    {
        ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment =
            AuthorizeNet.Environment.SANDBOX;

        var request = new createTransactionRequest
        {
            merchantAuthentication = CreateAuth(),
            refId = Guid.NewGuid().ToString("N")[..8],
            transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),
                amount = amount,
                profile = new customerProfilePaymentType
                {
                    customerProfileId = customerProfileId,
                    paymentProfile = new paymentProfile { paymentProfileId = paymentProfileId }
                }
            }
        };

        var controller = new createTransactionController(request);
        controller.Execute();
        return Task.CompletedTask;
    }
}
