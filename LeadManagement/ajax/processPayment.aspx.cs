using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement.ajax
{
    public class processPayment : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            var returnValue = string.Empty;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.CalculatePrintOrderAmount:
                {
                    actionResult = new ProcessActionResult
                    {
                        Status = false, Data = null,
                        Message = "Error calculating charged amount. Please review your order form."
                    };
                    try
                    {
                        //check if parameters are valid
                        var amount = AuthorizeCreditCard.CalculateChargedAmount(
                            ActionParameters.GetString("orderMetaData"));
                        if (amount.Amount > 0)
                        {
                            actionResult.Status = true;
                            actionResult.Data = new
                            {
                                amount = amount.Amount, tax = amount.Tax, shipping = amount.ShippingAndHandling
                            };
                            actionResult.Message = string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(
                            "AuthorizeCreditCard.ChargeCreditCard CalculatePrintOrderAmount try/catch error", ex));

                    }

                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;

                }

                case PageAction.ProcessPrintBrochurePayment:
                {
                    actionResult = new ProcessActionResult
                    {
                        Status = false, Data = null, Message = "Error processing order form"
                    };
                    try
                    {
                        actionResult = AuthorizeCreditCard.ChargeCreditCard(
                            ActionParameters.GetInt("idDocument"),
                            currentUser.IdAccount,
                            currentUser.IdAccountGroup,
                            currentUser.IdAppUser,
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

                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;

                }

                case PageAction.GetCustomerPaymentProfiles:
                {
                    var aResult = new ProcessActionResult
                    {
                        Status = false, Data = null, Message = "Error getting customer payment profiles"
                    };
                    try
                    {
                        aResult = AuthorizeCreditCard.GetCustomerPaymentProfiles(
                            currentUser.IdAccount,
                            currentUser.IdAccountGroup,
                            currentUser.IdAppUser);

                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(
                            "AuthorizeCreditCard.ChargeCreditCard GetCustomerPaymentProfiles try/catch error", ex));

                    }

                    returnValue = LeadManagementHelper.Serialize(aResult);
                    break;
                }
            }

            if (!Response.IsClientConnected)
            {
                return;
            }

            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}