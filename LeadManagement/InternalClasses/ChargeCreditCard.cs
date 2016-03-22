using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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
        private static void SaveTransactionErrorResponse(int IdDocument, createTransactionResponse Response, string OrderMetaData)
        {
            
            string serializedResponse = "";
            try
            {
                if (Response != null)
                {
                    //save the transaction and error in the log file in the log file 
                    SaveTransactionErrorResponse(IdDocument, Response, OrderMetaData);
                    if (Response.transactionResponse != null)
                    {
                        serializedResponse =
                         LeadManagementHelper.Serialize<transactionResponse>(Response.transactionResponse);


                    }
                    else
                    {
                        serializedResponse = Response.messages.message[0].code + "  " +
                                             Response.messages.message[0].text;

                    }
                }
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard TRANSACTION ERROR DATA IdDocument {0} {1} {2}", IdDocument, serializedResponse, OrderMetaData)));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.SaveTransactionErrorResponse IdDocument {0} {1} {2}", IdDocument, serializedResponse, OrderMetaData), ex));
            }
            
        }
        private static bool CreateOrderAndSaveTransactionSuccessResponse(int IdDocument, createTransactionResponse Response, string OrderMetaData, decimal Amount)
        {
            //string serializedResponse = LeadManagementHelper.ToXML<transactionResponse>(Response.transactionResponse);
            string serializedResponse = "";
            try
            {
                serializedResponse = LeadManagementHelper.Serialize<transactionResponse>(Response.transactionResponse);
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDocument", IdDocument),
                                                new SqlParameter("@TransactionLog", serializedResponse),
                                                new SqlParameter("@OrderMetaData", OrderMetaData),
                                                new SqlParameter("@TransactionAmount", Amount),
                                            };
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_CreatePrintOrder", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.CreateOrderAndSaveTransactionSuccessResponse IdDocument {0} {1} {2}", IdDocument, serializedResponse, OrderMetaData), ex));
            }
            return false;
            
        }

        public static ProcessActionResult ChargeCreditCard(int IdDocument, 
            int IdAccount, 
            int IdAccountGroup, 
            string CCardNumber, 
            string CCardExpDate, 
            string CCardCode, 
            string OrderMetaData)
        {
            try
            {
                decimal amount = CalculateChargedAmount(OrderMetaData);
                if (amount <= 0) return new ProcessActionResult()
                {
                    Status = false,
                    Message = "Invalid Amount",
                    Data = null
                };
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
                    amount = amount,
                    payment = paymentType,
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
                        //save response to DB
                        bool saveSuccess = CreateOrderAndSaveTransactionSuccessResponse(IdDocument, response, OrderMetaData, amount);
                        //that creates order
                        return new ProcessActionResult
                        {
                            Status = true,
                            Message = "Success",
                            Data = new { authCode = response.transactionResponse.authCode }
                        };

                    }
                }else
                {
                    SaveTransactionErrorResponse(IdDocument, response, OrderMetaData);
                    if (response != null)
                    {
                        //save the transaction and error in the log file in the log file 
                        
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

                        }
                        else
                        {
                            return new ProcessActionResult
                            {
                                Status = false,
                                Message =
                                    response.messages.message[0].code + "  " + response.messages.message[0].text,
                                Data = null
                            };

                        }
                    }

                }
                
                return new ProcessActionResult
                {
                    Status = false,
                    Message = "Error",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard Try/Catch Error: Account[{0}-{1}] IdDocument[{2}],OrderMetaData [{3}]", IdAccountGroup, IdAccount,IdDocument , OrderMetaData),  ex));
                return new ProcessActionResult() { Status = false, Message = "Error" };
            }
            

        }

        public static decimal CalculateChargedAmount(string OrderMetaData)
        {
            //serialize into dictionary
            Dictionary<string, object> orderSummary = (Dictionary<string, object>)LeadManagementHelper.Deserialize(OrderMetaData, typeof(Dictionary<string, object>));

            List<PriceItem> pricing = new List<PriceItem>
                                          {
                                              new PriceItem{Type="11x8.5", Range = "50-99", Price = 0.90D },
                                              new PriceItem{Type="11x8.5", Range = "100-199", Price = 0.78D },
                                              new PriceItem{Type="11x8.5", Range = "200", Price = 0.70D },

                                              new PriceItem{Type="11x17", Range = "50-99", Price = 2.0D },
                                              new PriceItem{Type="11x17", Range = "100-199", Price = 1.80D },
                                              new PriceItem{Type="11x17", Range = "200", Price = 1.60D },

                                              new PriceItem{Type="8.5x5.5", Range = "100-499", Price = 0.80D },
                                              new PriceItem{Type="8.5x5.5", Range = "500-2999", Price = 0.78D },
                                              new PriceItem{Type="8.5x5.5", Range = "3000", Price = 0.76D }

                                          };

            
            string range = "";
            int orderQty = Convert.ToInt32(orderSummary["Ship Quantity"]);
            
            string type = Convert.ToString(orderSummary["Item Description"]);
            type = type.Replace("x", "×");
            string shipping = Convert.ToString(orderSummary["Shipping Method"]);
            if(type.Contains("8.5\" × 11\"") || type.Contains("11\" × 8.5\"")) //11\" x 8.5\"
            {
                type = "11x8.5";
                if (orderQty >= 200) range = "200";
                else if (orderQty >= 100) range = "100-199";
                else if (orderQty >= 50) range = "50-99";
            }
            if (type.Contains("8.5\" × 5.5\"") || type.Contains("5.5\" × 8.5\""))
            {
                type = "8.5x5.5";
                if (orderQty >= 3000) range = "3000";
                else if (orderQty >= 500) range = "500-2999";
                else if (orderQty >= 100) range = "100-499";
            }
            if (type.Contains("11\" × 17\"") || type.Contains("17\" × 11\""))
            {
                type = "11x17";
                if (orderQty >= 200) range = "200";
                else if (orderQty >= 100) range = "100-199";
                else if (orderQty >= 50) range = "50-99";
            }
            
            PriceItem priceItem = pricing.FirstOrDefault(P => P.Range == range && P.Type == type);
            if (!object.Equals(priceItem, default(PriceItem)))
            {
                decimal subtotal = Convert.ToDecimal(orderQty * priceItem.Price * 1.0875);
                //must select shipping 
                if (shipping.Contains("FedEx Ground"))
                {
                    subtotal += 15.0M;
                }
                else if (shipping.Contains("FedEx Overnight"))
                {
                    subtotal += 7.5M;
                } else if (shipping.Contains("FedEx Saturday"))
                {
                     subtotal += 60.0M;
                }

                return Decimal.Round(subtotal, 2);

            }
            return 0m;

        }

       
    }

    public struct PriceItem
    {
        public string Type;
        public string Range;
        public double Price;
       
    }

}