using System;
using System.Data.SqlClient;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Subscribe : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ProcessActionResult result = new ProcessActionResult();
            string returnValue = "";
            switch (Action)
            {
                case PageAction.Unsubscribe:
                    string validationGuid = ActionParameters.GetString("id");
                    if(String.IsNullOrEmpty(validationGuid))
                    {
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Status=false, Message="We cannot unsubscribe you - please click the Unsubscribe link on your campaign email to usubscribe", Data=null});
                    }

                    SqlParameter[] parameters = new SqlParameter[]
                                                    {
                                                        new SqlParameter("@ValidationGuid", validationGuid),
                                                        
                                                    };
                    try
                    {
                        //TODO - what should we message to user if error?
                         
                        int rowsAffected = 0;
                        DbHelperSQL.RunProcedure("usp_CRM_UnsubscribeCampaignEmail", parameters, out rowsAffected);
                        returnValue =
                            LeadManagementHelper.Serialize((rowsAffected > 0)
                                                               ? new ProcessActionResult
                                                                     {
                                                                         Status = true,
                                                                         Message =
                                                                             "Successfully unsubscribed!",
                                                                         Data = null
                                                                     }
                                                               : new ProcessActionResult
                                                                     {
                                                                         Status = false,
                                                                         Message =
                                                                             "There was a problem unsubscribing - please contact your agent ...",
                                                                         Data = null
                                                                     });
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(String.Format("Unsubscribe ValidationGuid {0}", validationGuid), ex));
                    }
                    break;
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}