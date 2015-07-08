using System;
using Braintree;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Payment : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            var gateway = new BraintreeGateway
            {
                Environment = Braintree.Environment.SANDBOX,
                MerchantId = "94gyhx3hdfppbhbk",
                PublicKey = "tfp5gndbkg6qdfcq",
                PrivateKey = "8c0d2d57b6848f01c5b761cebfe17610"
            };
            switch (Action)
            {
                #region GetForm
                case PageAction.GetToken:
                    {
                        actionResult = new ProcessActionResult();
                        actionResult.Status = false;
                        actionResult.Data = null;
                        actionResult.Message = "";
                            
                        try
                        {
                            var clientToken = gateway.ClientToken.generate();
                            actionResult.Status = true;
                            actionResult.Data = new {token = clientToken};

                        }catch(Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException("Error generating Braintree token", ex));
            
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



