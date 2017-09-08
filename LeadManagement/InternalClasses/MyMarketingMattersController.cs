using System;
using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Xml.Serialization;
using System.Xml;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public static class MyMarketingMattersController
    {
        public static KeyValuePair<string, string> PunchoutToPortalAndGetRedirectUrl(string UserAgent,                                              
                                              string ArtworkURL,
                                              string ReturnURL,
                                              string IdDocument,
                                              string SupplierPartId,
                                              string Email, 
                                              string FirstName, 
                                              string LastName, 
                                              int IdAppUser,
                                              string UserType) {
            try
            {
                string mymarketmattersurl = "http://ttrsir.mymarketingmatters.com/GabrielsPunchout.asp";
                string identity = "fg9S64oCmOls";
                string secret = "4yqurFVL1zfD";
                string deploymentMode = "test"; //from dev lets return test
                string operation = "create";
                string version = "1.0";                
                string costCenter = "TTRGTTest";
                string domain = "DUNS";

                string browserFromURL = ReturnURL; // "ttrsir.mymarketingmatters.com";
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
                    BuyerCookie = Convert.ToString(IdAppUser)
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
                setuprequest.Extra = String.Format("<Profile> <ExtraInputField name=\"AgentType\">{0}</ExtraInputField> </Profile>", UserType );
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