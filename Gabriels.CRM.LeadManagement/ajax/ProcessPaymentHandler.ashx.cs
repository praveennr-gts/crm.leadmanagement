using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for ProcessPaymentHandler
    /// </summary>
    public class ProcessPaymentHandler : AjaxHandler, IReadOnlySessionState
    {
        private const string CalculatePrintOrderAmount = "CalculatePrintOrderAmount";
        private const string ProcessPrintBrochurePayment = "ProcessPrintBrochurePayment";
        private const string GetCustomerPaymentProfiles = "GetCustomerPaymentProfiles";

#pragma warning disable 1998
        public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
        {
            var currentUser = AuthenticationManager.CurrentUser;
            ProcessActionResult actionResult;
            switch (action)
            {
                case CalculatePrintOrderAmount:
                {
                    actionResult = new ProcessActionResult
                    {
                        Status = false,
                        Data = null,
                        Message = "Error calculating charged amount. Please review your order form."
                    };

                    try
                    {
                        //check if parameters are valid
                        var amount = AuthorizeCreditCard.CalculateChargedAmount(
                            ActionParameters.GetString("orderMetaData"));
                        if (amount.Amount > 0)
                        {
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new
                                {
                                    amount = amount.Amount, tax = amount.Tax, shipping = amount.ShippingAndHandling
                                },
                                Message = string.Empty
                            };
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(
                            "AuthorizeCreditCard.ChargeCreditCard CalculatePrintOrderAmount try/catch error", ex));
                    }

                    return actionResult;
                }

                case ProcessPrintBrochurePayment:
                {
                    actionResult = new ProcessActionResult
                    {
                        Status = false,
                        Data = null,
                        Message = "Error processing order form"
                    };

                    try
                    {
                        actionResult = AuthorizeCreditCard.ChargeCreditCard(
                            ActionParameters.GetInt("idDocument"),
                            currentUser.CurrentContext.IdAccount,
                            currentUser.CurrentContext.IdAccountGroup,
                            currentUser.CurrentContext.IdAppUser,
                            currentUser.Email,
                            ActionParameters.GetString("ccardNumber"),
                            ActionParameters.GetString("ccardExpDate"),
                            ActionParameters.GetString("ccardCVV"),
                            ActionParameters.GetString("customerProfileId"),
                            ActionParameters.GetString("paymentProfileId"),
                            !String.IsNullOrEmpty(ActionParameters.GetString("ccardSave")) &&
                            ActionParameters.GetString("ccardSave") == "Yes",
                            ActionParameters.GetString("orderMetaData"));
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(
                            "AuthorizeCreditCard.ChargeCreditCard ProcessPrintBrochurePayment try/catch error", ex));
                    }

                    return actionResult;
                }

                case GetCustomerPaymentProfiles:
                {
                    actionResult = new ProcessActionResult
                    {
                        Status = false,
                        Data = null,
                        Message = "Error getting customer payment profiles"
                    };

                    try
                    {
                        actionResult = AuthorizeCreditCard.GetCustomerPaymentProfiles(
                            currentUser.CurrentContext.IdAccount,
                            currentUser.CurrentContext.IdAccountGroup,
                            currentUser.IdAppUser);

                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(
                            "AuthorizeCreditCard.ChargeCreditCard GetCustomerPaymentProfiles try/catch error", ex));
                    }

                    return actionResult;
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }
        }
    }
}