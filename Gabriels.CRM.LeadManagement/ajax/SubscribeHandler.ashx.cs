using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for SubscribeHandler
    /// </summary>
    public class SubscribeHandler : AjaxHandler, IReadOnlySessionState
    {
        private const string Unsubscribe = "Unsubscribe";

#pragma warning disable 1998
        public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
        {
            var result = new ProcessActionResult();
            switch (action)
            {
                //TODO Check: Is this even used anymore? There isn't an api reference to ajax/subscribehandler.ashx (or to the now-deleted ajax/subscribe.aspx).
                case Unsubscribe:
                {
                    var validationGuid = ActionParameters.GetString("id");
                    if (string.IsNullOrEmpty(validationGuid))
                    {
                        result = new ProcessActionResult
                        {
                            Status = false,
                            Message =
                                "We cannot unsubscribe you - please click the Unsubscribe link on your campaign email to usubscribe",
                            Data = null
                        };
                    }

                    var parameters = new[]
                    {
                        new SqlParameter("@ValidationGuid", validationGuid),

                    };
                    try
                    {
                        //TODO - what should we message to user if error?
                        int rowsAffected;

                        //TODO Check: Co-variant array conversion from SqlParameter[] to IDataParameter[] can cause run-time exception on write operation.
                        DbHelperSQL.RunProcedure("usp_CRM_UnsubscribeCampaignEmail", parameters, out rowsAffected);
                        result = new ProcessActionResult
                        {
                            Status = rowsAffected > 0,
                            Message = rowsAffected > 0
                                ? "Successfully unsubscribed!"
                                : "There was a problem unsubscribing - please contact your agent ...",
                            Data = null
                        };
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(
                            new CRMException($"Unsubscribe ValidationGuid {validationGuid}", ex));
                    }

                    return result;
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }
        }
    }
}