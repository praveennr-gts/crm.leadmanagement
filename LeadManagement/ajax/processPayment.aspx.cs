
using System;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
    public class processPayment: BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region CalculatePrintOrderAmount
                case PageAction.CalculatePrintOrderAmount:
                    {
                        actionResult = new ProcessActionResult { Status = false, Data = null, Message = "Error calculating charged amount. Please review your order form." };
                        try
                        {
                            //check if parameters are valid
                            decimal amount = AuthorizeCreditCard.CalculateChargedAmount(ActionParameters.GetString("orderMetaData"));
                            if(amount > 0)
                            {
                                actionResult.Status = true;
                                actionResult.Data = new {amount = amount};
                                actionResult.Message = "";
                            }
                        }
                        catch (Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException("AuthorizeCreditCard.ChargeCreditCard try/catch error", ex));

                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    }
                #endregion
                #region ProcessPrintBrochurePayment
                case PageAction.ProcessPrintBrochurePayment:
                    {
                        actionResult = new ProcessActionResult {Status = false, Data = null, Message = "Error processing order form"};
                        try
                        {
                           //check if parameters are valid
                           actionResult = AuthorizeCreditCard.ChargeCreditCard(ActionParameters.GetInt("idDocument"),
                                curLoginUser.IdAccount, 
                                curLoginUser.IdAccountGroup, 
                                ActionParameters.GetString("ccardNumber"),
                                ActionParameters.GetString("ccardExpDate"),
                                ActionParameters.GetString("ccardCVV"),
                                ActionParameters.GetDecimal("ammount"), 
                                ActionParameters.GetString("orderMetaData"));
                        }
                        catch(Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException("AuthorizeCreditCard.ChargeCreditCard try/catch error", ex));
            
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                       
                    }
                #endregion
            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
    }
}



