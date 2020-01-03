using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Data.SqlClient;

namespace LeadManagement.Includes.ajax
{
    public class Subscribe : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var result = new ProcessActionResult();
            var returnValue = string.Empty;
            switch (Action)
            {
                case PageAction.Unsubscribe:
                {
                    var validationGuid = ActionParameters.GetString("id");
                    if (string.IsNullOrEmpty(validationGuid))
                    {
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                        {
                            Status = false,
                            Message =
                                "We cannot unsubscribe you - please click the Unsubscribe link on your campaign email to usubscribe",
                            Data = null
                        });
                    }

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ValidationGuid", validationGuid),

                    };
                    try
                    {
                        //TODO - what should we message to user if error?
                        var rowsAffected = 0;
                        DbHelperSQL.RunProcedure("usp_CRM_UnsubscribeCampaignEmail", parameters, out rowsAffected);
                        returnValue = LeadManagementHelper.Serialize((rowsAffected > 0)
                            ? new ProcessActionResult
                            {
                                Status = true,
                                Message = "Successfully unsubscribed!",
                                Data = null
                            }
                            : new ProcessActionResult
                            {
                                Status = false,
                                Message = "There was a problem unsubscribing - please contact your agent ...",
                                Data = null
                            });
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(
                            new CRMException($"Unsubscribe ValidationGuid {validationGuid}", ex));
                    }

                    break;
                }
            }

            if (!Response.IsClientConnected)
            {
                return;
            }

            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}