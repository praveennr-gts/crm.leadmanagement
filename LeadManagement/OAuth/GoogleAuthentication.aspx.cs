using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

//https://workflow.gabriels.net/browse/CLM-537 - refer to the doc attached
namespace LeadManagement
{
	public class GoogleAuthentication : Page
	{
		private string _code = "";
		public string Status = "";

		public IAccountBL AccountBL { get; set; }
		public IMD5Hasher MD5Hasher { get; set; }

		private const string GoogleAuthPath = "google_oauth";

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				string userState = Request["state"];
				if (!String.IsNullOrEmpty(userState))
				{

					//get the token 
					//confirm anti-forgery state token
					if (userState == (string)Session["antiforgerystate"])
					{
						_code = Request["code"];

						HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(LeadManagementHelper.GoogleSyncConfiguration.token_uri);

						string postData = "code=" + _code;
						postData += "&client_id=" + LeadManagementHelper.GoogleSyncConfiguration.client_id; 
						postData += "&client_secret=" + LeadManagementHelper.GoogleSyncConfiguration.client_secret; 
						postData += "&redirect_uri=" + (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/" + GoogleAuthPath;
						postData += "&grant_type=authorization_code";

						byte[] data = Encoding.UTF8.GetBytes(postData);
						httpWReq.Method = "POST";
						httpWReq.ContentType = "application/x-www-form-urlencoded";
						httpWReq.ContentLength = data.Length;

						try
						{

							using (Stream stream = httpWReq.GetRequestStream())
							{
								stream.Write(data, 0, data.Length);
							}
							HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
							Stream streamTxt = response.GetResponseStream();

							if (streamTxt != null)
							{
								string responseString = new StreamReader(streamTxt).ReadToEnd();
								OAuthSyncResponse obj = (OAuthSyncResponse)LeadManagementHelper.Deserialize(responseString, typeof(OAuthSyncResponse));
								if (!obj.Equals(default(OAuthSyncResponse)))
								{
									var success = await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token,
																		googleSyncEnabled: true,
																		googleSyncAccessToken: obj.access_token,
																		googleSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in).ToString(),
																		googleSyncRefreshToken: String.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token);

									if (success)
									{
										currentUser.GoogleSyncEnabled = true;
										Status = "success";
									}
								}
							}
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(String.Format("GoogleSync Getting Response from Google from {0} - {1}", Request.Url.Host, currentUser.Token), ex));
							Status = "error";
						}

						Session.Remove(userState);

					}
				}
				else
				{
					if (currentUser != null)
					{
						string state = MD5Hasher.GetHash(currentUser.Token);

						Session.Add("antiforgerystate", state);
						//&approval_prompt=force - this parameter should be included to re-prompt the user for consent before obtaining refresh token (if token was lost or something)
						//we should discuss when do we display the button - should we allow user to on/off the feature? .... 
						string authCodeUrl = String.Format(@"{0}?client_id={1}&approval_prompt=force&response_type=code&scope={2}&redirect_uri={3}&state={4}&access_type=offline",
							LeadManagementHelper.GoogleSyncConfiguration.auth_uri,
							LeadManagementHelper.GoogleSyncConfiguration.client_id,
							LeadManagementHelper.GoogleSyncConfiguration.scope,
							(Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/" + GoogleAuthPath,
							state
						);
						Response.Redirect(authCodeUrl);
					}
					else
					{
						ExceptionLogger.LogException(new CRMException(String.Format("GoogleSync - User is not logged in.")));
					}
				}
			}));
		}
	}
}