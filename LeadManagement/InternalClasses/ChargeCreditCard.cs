using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using AuthorizeNet.Api.Controllers;
using AuthorizeNet.Api.Contracts.V1;
using AuthorizeNet.Api.Controllers.Bases;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using System.Net;

namespace Gabriels.CRM.LeadManagement
{
    public class PaymentDetails
    {
        private decimal _amount;
        public decimal Amount
        {
            get { return _amount; }
        }
        private decimal _shipping;
        public decimal ShippingAndHandling
        {
            get { return _shipping; }
        }
        private decimal _tax;
        public decimal Tax
        {
            get { return _tax; }
        }
        
        public PaymentDetails (decimal Amount, decimal Ship, decimal Tax)
        {
            _amount = Amount;
            _shipping = Ship;
            _tax = Tax;
        }
    }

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
            //string serializedResponse = LeadManagementHelper.ToXml<transactionResponse>(Response.transactionResponse);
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


        public static bool SaveCustomerProfileResponse(int IdAppUser, string MaskedCCardNumber, string CCardType,createCustomerProfileResponse Response)
        {

            string serializedResponse = "";
            try
            {
                if (Response != null)
                {
                    //save the transaction and error in the log file in the log file 
                    if (Response.customerProfileId != null)
                    {
                        serializedResponse =
                         LeadManagementHelper.Serialize<createCustomerProfileResponse>(Response);

                        SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@CustomerProfileId", Response.customerProfileId),
                                                new SqlParameter("@MaskedCCardNumber", MaskedCCardNumber),
                                                new SqlParameter("@CCardType", CCardType),
                                                new SqlParameter("@CustomerProfilePaymentIdList", String.Join(",", Response.customerPaymentProfileIdList)),
                                                new SqlParameter("@CustomerShippingAddressIdList", String.Join( ",", Response.customerShippingAddressIdList)),
                                                new SqlParameter("@CustomerProfileLog", serializedResponse)
                                            };
                        int rowsAffected = 0;
                        DbHelperSQL.RunProcedure("usp_Utility_SaveAuthorizeNetCustomerProfile", parameters, out rowsAffected);
                        return (rowsAffected > 0);
                    }
                    else
                    {
                        serializedResponse = Response.messages.message[0].code + "  " +
                                             Response.messages.message[0].text;

                        ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.SaveCustomerProfileResponse Response Error {0} {1} ", IdAppUser, serializedResponse)));
                        
                    }
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard.SaveCustomerProfileResponse {0} {1} ", IdAppUser, serializedResponse), ex));
            }
            return false;
        }

        public static createCustomerProfileResponse CreateCustomerProfileFromTransaction(AuthorizeNetAuthenticationConfig MerchantAuthentication, string TransactionId, string Email, string MerchantCustomerId)
        {
            try
            {
                ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = MerchantAuthentication.Environment;
                ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
                                                                                                        {
                                                                                                            name =
                                                                                                                MerchantAuthentication
                                                                                                                .ApiLoginId,
                                                                                                            ItemElementName =
                                                                                                                ItemChoiceType.
                                                                                                                transactionKey,
                                                                                                            Item =
                                                                                                                MerchantAuthentication
                                                                                                                .TransactionKey,
                                                                                                        };
                //if "save cc" checkbox checked
                //TODO: discuss with Brian
                var customerProfile = new customerProfileBaseType
                {
                    merchantCustomerId = MerchantCustomerId,
                    email = Email, //? or logged account? 
                    description = "This is a sample customer profile"
                };
                var request = new createCustomerProfileFromTransactionRequest
                {
                    transId = TransactionId,
                    // You can either specify the customer information in form of customerProfileBaseType object
                    customer = customerProfile
                    //  OR   
                    // You can just provide the customer Profile ID
                    // customerProfileId = "123343"                
                };
                var controller = new createCustomerProfileFromTransactionController(request);
                controller.Execute();
                createCustomerProfileResponse response = controller.GetApiResponse();
                return response;        
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CreateCustomerProfileFromTransaction Try/Catch Error: transactionId[{0}] Email[{2}],MerchantCustomerId [{3}]", TransactionId, Email, MerchantCustomerId), ex));
                return null;
            }
            
        }

        public static ProcessActionResult GetCustomerPaymentProfiles(int IdAccount, int IdAccountGroup, int IdAppUser)
        { 
            
            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdAppUser", IdAppUser)
                                                };

            try
            {
                DataSet paymentprofiles = DbHelperSQL.RunProcedure("usp_Utility_GetAuthorizeNetCustomerProfile", parameters, "Files");
                if (paymentprofiles != null && paymentprofiles.Tables.Count > 0 && paymentprofiles.Tables[0].Rows.Count > 0)
                {
                    DataRow record = paymentprofiles.Tables[0].Rows[0] ;
                    string customerProfileId = (record.Table.Columns.Contains("CustomerProfileId")) ? Convert.ToString(record["CustomerProfileId"]) : "";
                    string customerPaymentProfileIdList = (record.Table.Columns.Contains("CustomerPaymentProfileIdList")) ? Convert.ToString(record["CustomerPaymentProfileIdList"]) : "";
                    //at this point it is one profile saved 
                    string maskedCCardNumber = (record.Table.Columns.Contains("MaskedCCardNumber")) ? Convert.ToString(record["MaskedCCardNumber"]) : "";
                    string ccardType = (record.Table.Columns.Contains("CCardType")) ? Convert.ToString(record["CCardType"]) : "";
                    string ccardName = "";
                    if(maskedCCardNumber != "" && ccardType!="")
                    {
                        ccardName = String.Format("{0} ending in {1}", ccardType, maskedCCardNumber);
                    }
                    string expDate = "XXXX";

                    return new ProcessActionResult()
                    {
                        Status = true,
                        Message = "",
                        Data = new {CCardNumber= maskedCCardNumber, CCardName = ccardName, CCardType = ccardType, CCardExpirationDate = expDate, CustomerProfileId = customerProfileId, CustomerPaymentProfileId = customerPaymentProfileIdList }
                    };
                    #region GetCustomerProfileRequest from authorize.net
                    /*
                     * if (!String.IsNullOrEmpty(customerProfileId))
                    {
                        ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.SANDBOX;
                        // define the merchant information (authentication / transaction id)
                        AuthorizeNetAuthenticationConfig merchantAuthentication = GetAuthentication(IdAccount, IdAccountGroup);
                        ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = merchantAuthentication.Environment;
                        ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
                                {
                                    name =  merchantAuthentication.ApiLoginId,
                                    ItemElementName = ItemChoiceType.transactionKey,
                                    Item =merchantAuthentication.TransactionKey,
                                };

                        var request = new getCustomerProfileRequest();
                        request.customerProfileId = customerProfileId;

                        // instantiate the controller that will call the service
                        var controller = new getCustomerProfileController(request);
                        controller.Execute();

                        getCustomerProfileResponse response = controller.GetApiResponse();

                        if (response != null && response.messages.resultCode == messageTypeEnum.Ok)
                        {
                                                       
                             return LeadManagementHelper.Serialize<customerProfileMaskedType>(response.profile);

                        }
                        else if (response != null)
                        {
                            string errorMessage =  response.messages.message[0].code + "  " +  response.messages.message[0].text;
                            ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard:GetCustomerPaymentProfiles CustomerProfileId:{0} IdAppUser:{1} Error:{2} ", customerProfileId, IdAppUser, errorMessage)));
                            return null;
                        }
                    }
                    */
                    #endregion

                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ChargeCreditCard:GetCustomerPaymentProfiles try/catch exception  IdAppUser:{0} ", IdAppUser), ex));

            }
            return new ProcessActionResult()
            {
                Status = false,
                Message = "",
                Data = null
            };

        }


        public static ProcessActionResult ChargeCreditCard(int IdDocument, 
            int IdAccount, 
            int IdAccountGroup,
            int IdAppUser, 
            string LoginUserEmail,
            string CCardNumber,
            string CCardExpDate,
            string CCardCode,
            string CustomerProfileId,
            string CustomerPaymentProfileId,
            bool CreateCustomerProfile,
            string OrderMetaData)
        {
            try
            {
				ServicePointManager.Expect100Continue = true;
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

				PaymentDetails paymentDetails = CalculateChargedAmount(OrderMetaData);
                decimal amount = paymentDetails.Amount;
                decimal tax = paymentDetails.Tax;
                decimal shippingandhandling = paymentDetails.ShippingAndHandling;

                if (amount <= 0)
                    return new ProcessActionResult()
                               {
                                   Status = false,
                                   Message = "Invalid Amount",
                                   Data = null
                               };
                ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.SANDBOX;

                // define the merchant information (authentication / transaction id)
                AuthorizeNetAuthenticationConfig merchantAuthentication = GetAuthentication(IdAccount, IdAccountGroup);
                ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = merchantAuthentication.Environment;
                ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType
                    ()
                                                                                               {
                                                                                                   name =
                                                                                                       merchantAuthentication
                                                                                                       .ApiLoginId,
                                                                                                   ItemElementName =
                                                                                                       ItemChoiceType.
                                                                                                       transactionKey,
                                                                                                   Item =
                                                                                                       merchantAuthentication
                                                                                                       .TransactionKey,
                                                                                               };
                

                var lineItems = new lineItemType[1];
                lineItems[0] = new lineItemType
                                   {
                                       itemId = IdDocument.ToString(),
                                       name = "Print Order",
                                       quantity = 100,
                                       unitPrice = new Decimal(0.10)
                                   };

                extendedAmountType t = new extendedAmountType {amount = tax, description = "tax", name = "tax"};
                extendedAmountType s = new extendedAmountType
                                           {
                                               amount = shippingandhandling,
                                               description = "shipping and handling",
                                               name = "shipping and handling"
                                           };

                Dictionary<string, object> orderSummary = (Dictionary<string, object>)LeadManagementHelper.Deserialize(OrderMetaData, typeof(Dictionary<string, object>));
                nameAndAddressType shipDetail = new nameAndAddressType();
                shipDetail.firstName = orderSummary["Name"].ToString();
                shipDetail.lastName = orderSummary["Name"].ToString();
                shipDetail.address  = orderSummary["Address"].ToString();
                shipDetail.city = orderSummary["City"].ToString();
                shipDetail.state  = orderSummary["State"].ToString();
                shipDetail.zip = orderSummary["Zip"].ToString();
                
                
                //TODO:ask Brian what else should we pass about CRM user...
                userField[] userData = new userField[]
                                           {
                                               new userField {name = "Email", value = orderSummary["E-mail"].ToString()},
                                               new userField {name = "Phone", value = orderSummary["Phone"].ToString()}
                                           };
                customerAddressType billto = new customerAddressType                 
                {firstName = orderSummary["Name"].ToString() , lastName = orderSummary["Name"].ToString()};

                transactionRequestType transactionRequest;
                if (!String.IsNullOrEmpty(CustomerPaymentProfileId))
                {
                    customerProfilePaymentType profileToCharge = new customerProfilePaymentType();
                    profileToCharge.customerProfileId = CustomerProfileId;
                    profileToCharge.paymentProfile = new paymentProfile { paymentProfileId = CustomerPaymentProfileId };

                   transactionRequest = new transactionRequestType
                        {
                            transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),    // refund type
                            amount = amount,
                            profile = profileToCharge,
                            tax = t,
                            shipping = s,
                            shipTo = shipDetail
                        };

                }else{
                    var creditCard = new creditCardType
                    {
                        cardNumber = CCardNumber,
                        expirationDate = CCardExpDate,
                        cardCode = CCardCode
                    };
                    var paymentType = new paymentType { Item = creditCard };
                
                    transactionRequest = new transactionRequestType
                    {
                        transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),    //charge the card
                        amount = amount,
                        payment = paymentType,
                        lineItems = lineItems,
                        tax = t,
                        shipping = s,
                        shipTo = shipDetail,
                        userFields = userData,
                        billTo = billto
                    };
                }
				
				var request = new createTransactionRequest { transactionRequest = transactionRequest };

                // instantiate the contoller that will call the service
                var controller = new createTransactionController(request);
                controller.Execute();

                // get the response from the service (errors contained if any)
                createTransactionResponse response = controller.GetApiResponse();                

                if (response != null && response.messages.resultCode == messageTypeEnum.Ok)
                {
                    if (response.transactionResponse != null)
                    {
                        bool saveSuccess = CreateOrderAndSaveTransactionSuccessResponse(IdDocument, response, OrderMetaData, amount);
                        bool saveProfileCreateSuccess = false;
                        string transactionId = response.transactionResponse.transId;
                        if (CreateCustomerProfile)
                        {
                            
                            createCustomerProfileResponse profileResponse = CreateCustomerProfileFromTransaction(merchantAuthentication, transactionId, orderSummary["E-mail"].ToString(), IdAppUser.ToString());
                            saveProfileCreateSuccess = SaveCustomerProfileResponse(IdAppUser,response.transactionResponse.accountNumber, response.transactionResponse.accountType,profileResponse);
                            //TODO: question what should we do here if returned value is false...
                        }                        
                        
                        //that creates order
                        return new ProcessActionResult
                        {
                            Status = true,
                            Message = "Success",
                            Data = new { authCode = response.transactionResponse.authCode, createOrder = saveSuccess, createProfile = CreateCustomerProfile, successCreateProfile=saveProfileCreateSuccess }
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

        public static PaymentDetails CalculateChargedAmount(string OrderMetaData)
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
            
            string type = Convert.ToString(orderSummary["DocumentSizeType"]);
            //type = type.Replace("x", "×");
            string shipping = Convert.ToString(orderSummary["Shipping Method"]);
            if(type.Contains("8.5x11") || type.Contains("11x8.5")) 
            {
                type = "11x8.5";
                if (orderQty >= 200) range = "200";
                else if (orderQty >= 100) range = "100-199";
                else if (orderQty >= 50) range = "50-99";
            }
            if (type.Contains("8.5x5.5") || type.Contains("5.5x8.5"))
            {
                type = "8.5x5.5";
                if (orderQty >= 3000) range = "3000";
                else if (orderQty >= 500) range = "500-2999";
                else if (orderQty >= 100) range = "100-499";
            }
            if (type.Contains("11x17") || type.Contains("17x11"))
            {
                type = "11x17";
                if (orderQty >= 200) range = "200";
                else if (orderQty >= 100) range = "100-199";
                else if (orderQty >= 50) range = "50-99";
            }
            
            PriceItem priceItem = pricing.FirstOrDefault(P => P.Range == range && P.Type == type);
            if (!object.Equals(priceItem, default(PriceItem)))
            {
                decimal  subtotal = Convert.ToDecimal(orderQty * priceItem.Price * 1.0875);
                decimal tax = Convert.ToDecimal(orderQty * priceItem.Price * 0.0875);
                decimal shippingAndHandling = 0M;
                //must select shipping 
                if (shipping.Contains("FedEx Ground"))
                {
                    shippingAndHandling = 15.0M;
                    subtotal += 15.0M;
                }
                else if (shipping.Contains("FedEx Overnight"))
                {
                    shippingAndHandling = 7.5M;
                    subtotal += 7.5M;
                } else if (shipping.Contains("FedEx Saturday"))
                {
                    shippingAndHandling = 60.0M;
                     subtotal += 60.0M;
                }


                return new PaymentDetails(Decimal.Round(subtotal, 2), Decimal.Round(shippingAndHandling, 2), Decimal.Round(tax, 2));

            }
            return new PaymentDetails(0m, 0m, 0m);

        }        
       
    }

    public struct PriceItem
    {
        public string Type;
        public string Range;
        public double Price;
       
    }
    public class ProfilePaymentInfo 
    {
        string _number;
        public string CCardNumber {
            get
            {
                return _number;
            }
        }
        string _expdate;
        public string CCardExpirationDate {
            get
            {
                return _expdate;
            }
        }
        string _type;
        public string CCardType
        {
            get
            {
                return _type;
            }
        }
        public  ProfilePaymentInfo(){}
        public ProfilePaymentInfo(string number, string expdate, string type)
        {
            _number = number;
            _expdate = expdate;
            _type = type;
        }
    }

}