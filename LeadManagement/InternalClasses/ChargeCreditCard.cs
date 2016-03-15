using System;
using System.Data;
using System.Data.SqlClient;
using AuthorizeNet.Api.Controllers;
using AuthorizeNet.Api.Contracts.V1;
using AuthorizeNet.Api.Controllers.Bases;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class AuthorizeNetAuthenticationConfig
    {
        public string ApiLoginId { get; set; }
        public string TransactionKey { get; set; }
        public AuthorizeNet.Environment Environment { get; set; }

        public AuthorizeNetAuthenticationConfig(DataRow Record)
        {
            ApiLoginId = (Record.Table.Columns.Contains("AuthNetLoginId")) ? Convert.ToString(Record["AuthNetLoginId"]) : "";
            TransactionKey = (Record.Table.Columns.Contains("AuthNetTransKey")) ? Convert.ToString(Record["AuthNetTransKey"]) : "";
            string env = (Record.Table.Columns.Contains("Environment")) ? Convert.ToString(Record["Environment"]) : "Sandbox";
            Environment = env == "Production" ? AuthorizeNet.Environment.PRODUCTION : AuthorizeNet.Environment.SANDBOX;
        }
        

    }

    public static class AuthorizeCreditCard
    {
        
        private static AuthorizeNetAuthenticationConfig GetAuthentication(int IdAccount, int IdAccountGroup)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                              
                                            };
            try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_Configuration_OrderPrint", parameters, "config");
                return new AuthorizeNetAuthenticationConfig(ds.Tables[0].Rows[0]);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.GetAuthentication IdAccount {0}", IdAccount), ex));
            }
            return null;


        }
        private static bool SaveTransactionResponse(int IdDocument, createTransactionResponse Response, string OrderMetaData)
        {
            //string serializedResponse = LeadManagementHelper.ToXML<transactionResponse>(Response.transactionResponse);
            string serializedResponse = LeadManagementHelper.Serialize<transactionResponse> (Response.transactionResponse);
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDocument", IdDocument),
                                                new SqlParameter("@TransactionLog", serializedResponse),
                                                new SqlParameter("@OrderMetaData", OrderMetaData)
                                              
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_CreatePrintOrder", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.SaveTransactionResponse IdDocument {0} {1} {2}", IdDocument, serializedResponse, OrderMetaData), ex));
            }
            return false;
            
        }

        public static ProcessActionResult ChargeCreditCard(int IdDocument, 
            int IdAccount, 
            int IdAccountGroup, 
            string CCardNumber, 
            string CCardExpDate, 
            string CCardCode, 
            decimal Amount, 
            string OrderMetaData)
        {
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.SANDBOX;

            // define the merchant information (authentication / transaction id)
            AuthorizeNetAuthenticationConfig merchantAuthentication = GetAuthentication(IdAccount, IdAccountGroup);
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = merchantAuthentication.Environment;
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
            {
                name = merchantAuthentication.ApiLoginId,
                ItemElementName = ItemChoiceType.transactionKey,
                Item = merchantAuthentication.TransactionKey,
            };
            var creditCard = new creditCardType
            {
                cardNumber = CCardNumber,
                expirationDate = CCardExpDate,
                cardCode = CCardCode
            };

            //TODO: Should we pass document object, how to make all calculations? Name, quatity and amount? ....

            var paymentType = new paymentType { Item = creditCard };
            var lineItems = new lineItemType[1];
            lineItems[0] = new lineItemType { itemId = IdDocument.ToString(), name = "Print Order", quantity = 100, unitPrice = new Decimal(0.10) };
            var transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),    //charge the card
                amount = Amount,
                payment = paymentType,
                lineItems = lineItems
            };
           
            var request = new createTransactionRequest { transactionRequest = transactionRequest };

            // instantiate the contoller that will call the service
            var controller = new createTransactionController(request);
            controller.Execute();

            // get the response from the service (errors contained if any)
            var response = controller.GetApiResponse();
            
            //save response to DB
            bool saveSuccess = SaveTransactionResponse(IdDocument, response, OrderMetaData);

            if (response != null && response.messages.resultCode == messageTypeEnum.Ok)
            {
                if (response.transactionResponse != null)
                {
                    return new ProcessActionResult
                    {
                        Status = true,
                        Message = "Success" ,
                        Data = new { authCode = response.transactionResponse.authCode }
                    };

                }
            }
            else if (response != null)
            {
                //Console.WriteLine("Error: " + response.messages.message[0].code + "  " + response.messages.message[0].text);
                if (response.transactionResponse != null)
                {
                    return new ProcessActionResult
                               {
                                   Status = false,
                                   Message =
                                       response.transactionResponse.errors[0].errorCode + " " +
                                       response.transactionResponse.errors[0].errorText,
                                   Data = null
                               };
                    

                } else {
                    return new ProcessActionResult
                               {
                                   Status = false,
                                   Message =
                                       response.messages.message[0].code + "  " + response.messages.message[0].text,
                                   Data = null
                               };
                    
                }
            }

            return new ProcessActionResult
            {
                Status = false,
                Message = "Error",
                Data = null
            };

        }

        /*public static ANetApiResponse Run(String ApiLoginID, String ApiTransactionKey, decimal amount)
        {
            Console.WriteLine("Charge Credit Card Sample");

            ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.SANDBOX;

            // define the merchant information (authentication / transaction id)
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
            {
                name = ApiLoginID,
                ItemElementName = ItemChoiceType.transactionKey,
                Item = ApiTransactionKey,
            };

            var creditCard = new creditCardType
            {
                cardNumber = "4111111111111111",
                expirationDate = "0718",
                cardCode = "123"
            };

            var billingAddress = new customerAddressType
            {
                firstName = "John",
                lastName = "Doe",
                address = "123 My St",
                city = "OurTown",
                zip = "98004"
            };

            //standard api call to retrieve response
            var paymentType = new paymentType { Item = creditCard };

            // Add line Items
            var lineItems = new lineItemType[2];
            lineItems[0] = new lineItemType { itemId = "1", name = "t-shirt", quantity = 2, unitPrice = new Decimal(15.00) };
            lineItems[1] = new lineItemType { itemId = "2", name = "snowboard", quantity = 1, unitPrice = new Decimal(450.00) };

            var transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),    // charge the card

                amount = amount,
                payment = paymentType,
                billTo = billingAddress,
                lineItems = lineItems
            };
            
            var request = new createTransactionRequest { transactionRequest = transactionRequest };
            
            // instantiate the contoller that will call the service
            var controller = new createTransactionController(request);
            controller.Execute();
            
            // get the response from the service (errors contained if any)
            var response = controller.GetApiResponse();

            if (response != null && response.messages.resultCode == messageTypeEnum.Ok)
            {
                if (response.transactionResponse != null)
                {
                    Console.WriteLine("Success, Auth Code : " + response.transactionResponse.authCode);
                }
            }
            else if(response != null)
            {
                Console.WriteLine("Error: " + response.messages.message[0].code + "  " + response.messages.message[0].text);
                if (response.transactionResponse != null)
                {
                    Console.WriteLine("Transaction Error : " + response.transactionResponse.errors[0].errorCode + " " + response.transactionResponse.errors[0].errorText);
                }
            }

            return response;
        }*/
        /*public static ANetApiResponse Run(String ApiLoginID, String ApiTransactionKey, decimal Amount)
        {
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.SANDBOX;

            // define the merchant information (authentication / transaction id)
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
            {
                name = ApiLoginID,
                ItemElementName = ItemChoiceType.transactionKey,
                Item = ApiTransactionKey,
            };

            var creditCard = new creditCardType
            {
                cardNumber = "4111111111111111",
                expirationDate = "0718"
            };

            //standard api call to retrieve response
            var paymentType = new paymentType { Item = creditCard };

            var transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authOnlyTransaction.ToString(),    // authorize only
                amount = Amount,
                payment = paymentType
            };

            var request = new createTransactionRequest { transactionRequest = transactionRequest };

            // instantiate the contoller that will call the service
            var controller = new createTransactionController(request);
            controller.Execute();

            // get the response from the service (errors contained if any)
            var response = controller.GetApiResponse();

            //validate
            if (response != null && response.messages.resultCode == messageTypeEnum.Ok)
            {
                if (response.transactionResponse != null)
                {
                    //Console.WriteLine("Success, Auth Code : " + response.transactionResponse.authCode);
                }
            }
            else if (response != null)
            {
                Console.WriteLine("Error: " + response.messages.message[0].code + "  " + response.messages.message[0].text);
                if (response.transactionResponse != null)
                {
                    //Console.WriteLine("Transaction Error : " + response.transactionResponse.errors[0].errorCode + " " + response.transactionResponse.errors[0].errorText);
                }
            }

            return response;
        }*/
    }
}