using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.MyMarketingMatters;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.MyMarketingMatters;

namespace Gabriels.CRM.BusinessLayer.MyMarketingMatters
{
	public class MarketingMattersBL : BaseBL, IMarketingMattersBL
	{
		private readonly IMarketingMattersDAL _marketingMattersDAL;
		private readonly IJSSerializer _jsSerializer;

		public MarketingMattersBL(IMarketingMattersDAL marketingMattersDAL, IJSSerializer jsSerializer)
		{
			_marketingMattersDAL = marketingMattersDAL;
			_jsSerializer = jsSerializer;
		}

		public async Task<MarketingMatters> GetMyMarketingMattersAsync(int iDAccountGroup, int iDAccount)
		{
            var marketingJson = await _marketingMattersDAL.GetMyMarketingMattersAsync(iDAccountGroup, iDAccount);
            return _jsSerializer.Deserialize<MarketingMatters>(marketingJson);
		}

		public async Task<Tuple<string,string>> PunchoutToPortalAndGetRedirectUrl(string userAgent, string artworkUrl,
			string returnUrl, string idDocument, string supplierPartId, string buyerSessionId,
			ApplicationUser currentUser, MarketingMatters marketingMatters) 
        {
            try
            {
                string email = currentUser.Email;
                string firstName = currentUser.FirstName;
                string lastName = currentUser.LastName;
                string userType = currentUser.RecordType == RecordType.Agent ? "Agent" : "Admin";
                if (marketingMatters.TestMode)
                {
                    //overrides for test mode 
                    email = marketingMatters.TestEmail;
                    firstName = marketingMatters.TestFirstName;
                    lastName = marketingMatters.TestLastName;
                }

				string myMarketMattersUrl = marketingMatters.Url;
                string identity = marketingMatters.Identity;
                string secret = marketingMatters.Secret;
                string deploymentMode = marketingMatters.DeploymentMode; //from dev lets return test
                string operation = marketingMatters.Operation;
                string version = marketingMatters.Version;
                string costCenter = marketingMatters.CostCenter;
                string domain = marketingMatters.Domain;

                string browserFromUrl = returnUrl;
                XmlSerializer serializer = new XmlSerializer(typeof(cXML));
                cXML punchoutRequest = new cXML { Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff"), Version = version, PayloadId = "", Lang = "en" };
                cXMLHeader header = new cXMLHeader();
                cXMLRequest request = new cXMLRequest();

                //set header
                cXMLFromTo headerFrom = new cXMLFromTo();
                headerFrom.Credential = new Credential { Domain = domain, Identity = identity };
                cXMLFromTo headerTo = new cXMLFromTo();
                headerTo.Credential = new Credential { Domain = domain, Identity = "" };
                Credential senderCredential = new Credential();
                senderCredential.Domain = "NetworkUserId";
                senderCredential.SharedSecret = secret;
                header.From = headerFrom;
                header.To = headerTo;

                header.Sender = new cXMLHeaderSender();
                header.Sender.Credential = senderCredential;
                header.Sender.UserAgent = userAgent;
                punchoutRequest.Header = header;

                //set request
                request.DeploymentMode = deploymentMode;
                cXMLRequestPunchOutSetupRequest setuprequest = new cXMLRequestPunchOutSetupRequest
                {
                    Operation = operation,
                    BuyerCookie = buyerSessionId
                };

                cXMLRequestPunchOutSetupRequestBrowserFormPost formpost = new cXMLRequestPunchOutSetupRequestBrowserFormPost { Url = browserFromUrl };
                setuprequest.BrowserFormPost = formpost;

                List<cXMLRequestPunchOutSetupRequestExtrinsic> extrinsic = new List<cXMLRequestPunchOutSetupRequestExtrinsic>
                {
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "CostCenter", Value = costCenter },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "FirstName", Value = firstName },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "LastName", Value = lastName },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "UserEmail", Value = email },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "Username", Value = email },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "UniqueName", Value = email },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "StartPoint", Value = "category" },
                    new cXMLRequestPunchOutSetupRequestExtrinsic { Name = "ArtworkURL", Value = artworkUrl }
                };

                setuprequest.Extrinsic = extrinsic.ToArray();
                setuprequest.Extra =
	                $"<Profile> <ExtraInputField name=\"AgentType\">{userType}</ExtraInputField> </Profile>";
                List<cXMLRequestPunchOutSetupRequestSelectedItemItemID> selectedItem = new List<cXMLRequestPunchOutSetupRequestSelectedItemItemID> { new cXMLRequestPunchOutSetupRequestSelectedItemItemID { SupplierPartId = supplierPartId } };
                setuprequest.SelectedItem = selectedItem.ToArray();

                request.PunchOutSetupRequest = setuprequest;

                punchoutRequest.Request = request;
                string requestXml;



                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww, new XmlWriterSettings() { OmitXmlDeclaration = true }))
                    {
                        serializer.Serialize(writer, punchoutRequest);
                        requestXml = sww.ToString();
                        ExceptionLogger.LogInfo(new CRMException("-- MMM REQUEST --" + requestXml));
                    }
                }
                byte[] postData = Encoding.UTF8.GetBytes("xml=" + HttpUtility.UrlEncode(requestXml));
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(myMarketMattersUrl);
                webrequest.ContentLength = postData.Length;
                webrequest.ContentType = "application/x-www-form-urlencoded";
                webrequest.Method = "POST";
                using (Stream stream = webrequest.GetRequestStream())
                {
                    stream.Write(postData, 0, postData.Length);
                }

                var response = (HttpWebResponse)webrequest.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseStr = new StreamReader(responseStream).ReadToEnd();
                    ExceptionLogger.LogInfo(new CRMException("-- MMM RESPONSE --" + responseStr));
                    using (TextReader reader = new StringReader(responseStr))
                    {
	                    var resultingMessage = (cXML)serializer.Deserialize(reader);
	                    return resultingMessage.Response.Status.Code == "200" ?
                            new Tuple<string, string>(resultingMessage.Response.PunchOutSetupResponse.StartPage.Url, null) :
                            new Tuple<string, string>(null, "ErrorProcessingAction:" + resultingMessage.Response.Status.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
	                $"MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl {artworkUrl},{idDocument}", ex));

            }
            return new Tuple<string, string>(null, "Error Connecting to MarketingMatters Portal");
        }
    }
}
