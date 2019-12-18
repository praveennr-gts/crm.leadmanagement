using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement
{
	public class OAuth : BasePage
	{
		private string _code = string.Empty;
		private const string ProtocolHeader = "X-Forwarded-Proto";

		public bool Success = false;

		public string OAuthType { get; set; }

		public IAccountBL AccountBL { get; set; }
		public IMD5Hasher MD5Hasher { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				OAuthType = Request["type"];

				if (Action != PageAction.GoogleOAuth && Action != PageAction.Office365OAuth)
				{
					ExceptionLogger.LogException(new CRMException(string.Format("OAuth type not supported: {0}", OAuthType)));
				}
				else
				{
					var oauthSyncConfiguration = GetOAuthSyncConfiguration();

					var currentUser = AuthenticationManager.CurrentUser;

					string userState = Request["state"];

					if (!string.IsNullOrEmpty(userState))
					{

						if (userState == (string)Session["antiforgerystate"])
						{
							_code = Request["code"];

							HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(oauthSyncConfiguration.token_uri);

							string postData = "code=" + _code;
							postData += "&client_id=" + oauthSyncConfiguration.client_id;
							postData += "&client_secret=" + HttpUtility.UrlEncode(oauthSyncConfiguration.client_secret); //for office365 the client secret needs to be url encoded
							postData += "&redirect_uri=" + (IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/" + oauthSyncConfiguration.crm_oauth_path;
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

									ExceptionLogger.LogInfo(new CRMException(String.Format("OAuth Response: {0}", response)));
									
									OAuthSyncResponse obj = (OAuthSyncResponse)LeadManagementHelper.Deserialize(responseString, typeof(OAuthSyncResponse));
									if (!obj.Equals(default(OAuthSyncResponse)))
									{
										var success = Action == PageAction.GoogleOAuth
															? await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token,
																			googleSyncEnabled: true,
																			googleSyncAccessToken: obj.access_token,
																			googleSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in).ToString(),
																			googleSyncRefreshToken: String.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token)

															: await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token,
																			exchangeSyncEnabled: true,
																			exchangeSyncAccessToken: obj.access_token,
																			exchangeSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in).ToString(),
																			exchangeSyncRefreshToken: String.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token);

										if (success)
										{
											if (Action == PageAction.GoogleOAuth)
											{
												currentUser.GoogleSyncEnabled = true;
											}
											else
											{
												currentUser.ExchangeSyncEnabled = true;
											}

											Success = true;
										}
									}
								}
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(String.Format("Getting OAuth Response from {0} - {1}", Request.Url.Host, currentUser.Token), ex));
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
								oauthSyncConfiguration.auth_uri,
								oauthSyncConfiguration.client_id,
								oauthSyncConfiguration.scope,
								(IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/" + oauthSyncConfiguration.crm_oauth_path,
								state
							);
							Response.Redirect(authCodeUrl);
							return;
						}
						else
						{
							ExceptionLogger.LogException(new CRMException(String.Format("OAuth - User is not logged in")));
						}
					}

					if (!Success)
					{
						Response.Redirect("/error");
					}
					else
					{
						Response.Redirect("/profilemanager");
					}
				}
			}));
		}

		private bool IsSecureConnection
		{
			get
			{
				if (Action == PageAction.Office365OAuth) return true;

				var protocol = Request.Headers[ProtocolHeader] ?? string.Empty;

				return Request.IsSecureConnection || String.Equals(protocol.Trim(), "https", StringComparison.InvariantCultureIgnoreCase);
			}
		}

		private OAuthSyncConfiguration GetOAuthSyncConfiguration()
		{
			return Action == PageAction.GoogleOAuth ? LeadManagementHelper.GoogleSyncConfiguration : LeadManagementHelper.Office365SyncConfiguration;
		}
	}
}