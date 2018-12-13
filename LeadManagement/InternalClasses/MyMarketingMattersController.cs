using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Gabriels.CRM.LeadCore.Utilities;
using System.Xml.Serialization;
using System.Xml;
using System.Web;
using System.Data.SqlClient;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadManagement
{
    public class MyMarketingMattersConfig
    {
        #region fields
        public string Url { get; set; }
        public string Identity { get; set; }
        public string Secret { get; set; }
        public string DeploymentMode { get; set; }
        public string Operation { get; set; }
        public string Version { get; set; }
        public string CostCenter { get; set; }
        public string Domain { get; set; }
        public string TestEmail { get; set; }
        public string TestFirstName { get; set; }
        public string TestLastName { get; set; }
        public bool TestMode { get; set; }
        #endregion

    }
    public static class MyMarketingMattersController
    {
        public static MyMarketingMattersConfig GetMyMarketingMattersConfig(int IdAccount, int IdAccountGroup) {
            MyMarketingMattersConfig config = null; 

            try
            {
                SqlParameter[] parameters = new SqlParameter[]{new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)};
                
                    DataSet mmmconfig = DbHelperSQL.RunProcedure("usp_CRM_GetMyMarketingMattersConfig", parameters, "config");
                    if (mmmconfig != null && mmmconfig.Tables.Count > 0 && mmmconfig.Tables[0].Rows.Count > 0  )
                    {
                        DataRow configRecord = mmmconfig.Tables[0].Rows[0];                        
                        config = (MyMarketingMattersConfig)LeadManagementHelper.Deserialize(Convert.ToString(configRecord["MarketingMattersConfig"]),
                                                                               typeof(MyMarketingMattersConfig));
                    }             

                
            }
            catch (Exception ex)
            {
                config = null;
                ExceptionLogger.LogException(new CRMException("GetMyMarketingMattersConfig Deserialization error", ex));
            }

            return config;
        }
        [RequiresAuthentication]
        public static KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string UserAgent,                                              
                                              string ArtworkURL,
                                              string ReturnURL,
                                              string IdDocument,
                                              string SupplierPartId,
                                              string BueyrSessionId
                                              ) {
            try
            {
                var currentUser = AuthenticationManager.CurrentUser;

                string Email = currentUser.Email;
                string FirstName = currentUser.FirstName;
                string LastName = currentUser.LastName;
                int IdAppUser = currentUser.IdAppUser;
                int IdAccount = currentUser.IdAccount;
                int IdAccountGroup = currentUser.IdAccountGroup;
				string userType = currentUser.RecordType == RecordType.Agent ||
									currentUser.RecordType == RecordType.Consultant ||
									currentUser.RecordType == RecordType.Manager ||
									currentUser.RecordType == RecordType.TeamMember ? "Agent" : "Admin";
                MyMarketingMattersConfig config = GetMyMarketingMattersConfig(IdAccount, IdAccountGroup);
                if (config.TestMode)
                {
                    //overrides for test mode 
                    Email = config.TestEmail;
                    FirstName = config.TestFirstName;
                    LastName = config.TestLastName;
                }

                if (config == null) {
                    return new KeyValuePair<string, string>(null, "Error Getting MyMarketingMatters Configuration");
                }

                string mymarketmattersurl = config.Url;
                string identity = config.Identity;
                string secret = config.Secret;
                string deploymentMode = config.DeploymentMode; //from dev lets return test
                string operation = config.Operation ;
                string version = config.Version;
                string costCenter = config.CostCenter;
                string domain = config.Domain;

                string browserFromURL = ReturnURL; 
                XmlSerializer serializer = new XmlSerializer(typeof(cXML));
                cXML punchoutRequest = new cXML { timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff"), version = version, payloadID = "", lang = "en" };
                cXMLHeader header = new cXMLHeader();
                cXMLRequest request = new cXMLRequest();
                cXMLHeaderSender headersender = new cXMLHeaderSender();
                //set header
                cXMLFromTo headerfrom = new cXMLFromTo();
                headerfrom.Credential = new Credential { domain = domain, Identity = identity };
                cXMLFromTo headerto = new cXMLFromTo();
                headerto.Credential = new Credential { domain = domain, Identity = "" };
                Credential sendercredential = new Credential();
                sendercredential.domain = "NetworkUserId";
                sendercredential.SharedSecret = secret;
                header.From = headerfrom;
                header.To = headerto;

                header.Sender = new cXMLHeaderSender();
                header.Sender.Credential = sendercredential;
                header.Sender.UserAgent = UserAgent;
                punchoutRequest.Header = header;
                //set request
                request.deploymentMode = deploymentMode;
                cXMLRequestPunchOutSetupRequest setuprequest = new cXMLRequestPunchOutSetupRequest
                {
                    operation = operation,
                    BuyerCookie = BueyrSessionId
                };

                cXMLRequestPunchOutSetupRequestBrowserFormPost formpost = new cXMLRequestPunchOutSetupRequestBrowserFormPost { URL = browserFromURL };
                setuprequest.BrowserFormPost = formpost;

                List<cXMLRequestPunchOutSetupRequestExtrinsic> extrinsic = new List<cXMLRequestPunchOutSetupRequestExtrinsic>();
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "CostCenter", Value = costCenter });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "FirstName", Value = FirstName });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "LastName", Value = LastName });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "UserEmail", Value = Email });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "Username", Value = Email });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "UniqueName", Value = Email });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "StartPoint", Value = "category" });
                extrinsic.Add(new cXMLRequestPunchOutSetupRequestExtrinsic { name = "ArtworkURL", Value = ArtworkURL });

                setuprequest.Extrinsic = extrinsic.ToArray();
                setuprequest.Extra = String.Format("<Profile> <ExtraInputField name=\"AgentType\">{0}</ExtraInputField> </Profile>", userType);
                List<cXMLRequestPunchOutSetupRequestSelectedItemItemID> selectedItem = new List<cXMLRequestPunchOutSetupRequestSelectedItemItemID> { new cXMLRequestPunchOutSetupRequestSelectedItemItemID { SupplierPartID = SupplierPartId } };
                setuprequest.SelectedItem = selectedItem.ToArray();

                request.PunchOutSetupRequest = setuprequest;

                punchoutRequest.Request = request;
                string requestXml = "";

                

                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww, new XmlWriterSettings() { OmitXmlDeclaration = true }))
                    {
                        serializer.Serialize(writer, punchoutRequest);
                        requestXml = sww.ToString();
                        ExceptionLogger.LogException(new CRMException("-- MMM REQUEST --" + requestXml));                        
                    }
                }                
                byte[] postdata = Encoding.UTF8.GetBytes("xml=" + HttpUtility.UrlEncode(requestXml));
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(mymarketmattersurl);
                webrequest.ContentLength = postdata.Length;
                webrequest.ContentType = "application/x-www-form-urlencoded";
                webrequest.Method = "POST";
                using (Stream stream = webrequest.GetRequestStream())
                {
                    stream.Write(postdata, 0, postdata.Length);
                }             
                HttpWebResponse response;
                response = (HttpWebResponse)webrequest.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseStr = new StreamReader(responseStream).ReadToEnd();
                    ExceptionLogger.LogException(new CRMException("-- MMM RESPONSE --" + responseStr));
                    cXML resultingMessage;
                    using (TextReader reader = new StringReader(responseStr))
                    {
                        resultingMessage = (cXML)serializer.Deserialize(reader);
                        if (resultingMessage.Response.Status.code == "200")
                        {
                            string redirectUrl = resultingMessage.Response.PunchOutSetupResponse.StartPage.URL;
                            return new KeyValuePair<string, string>(resultingMessage.Response.PunchOutSetupResponse.StartPage.URL, null);
                        }
                        else
                        {
                            return new KeyValuePair<string, string>(null, "ErrorProcessingAction:" + resultingMessage.Response.Status.text);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl {0},{1}", ArtworkURL, IdDocument), ex));

            }
            return new KeyValuePair<string, string>(null, "Error Connecting to MyMarketingMatters Portal");

        }
    }
}