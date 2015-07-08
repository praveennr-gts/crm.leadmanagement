using System;
using Braintree;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public class Credits : BasePage
    {
        protected string ClientToken { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nonce = Request.Form["payment_method_nonce"];
            var gateway = new BraintreeGateway
            {
                Environment = Braintree.Environment.SANDBOX,
                MerchantId = "94gyhx3hdfppbhbk",
                PublicKey = "tfp5gndbkg6qdfcq",
                PrivateKey = "8c0d2d57b6848f01c5b761cebfe17610"
            };
            if(!String.IsNullOrEmpty(nonce))
            {
                var request = new TransactionRequest
                {
                    Amount = 100.00M,
                    PaymentMethodNonce = nonce
                };

                Result<Transaction> result = gateway.Transaction.Sale(request);
                bool success = result.IsSuccess();
                Transaction transaction = result.Target;
                
            }else
            {
                try
                {
                    ClientToken = gateway.ClientToken.generate();

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException("Error generating Braintree token", ex));

                }
            }
            
            
        }
    }
}