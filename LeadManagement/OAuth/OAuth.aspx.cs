using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.Globalization;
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
		public bool Success;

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
					ExceptionLogger.LogException(new CRMException($"OAuth type not supported: {OAuthType}"));
				}
				else
				{
					var oauthSyncConfiguration = GetOAuthSyncConfiguration();
					var currentUser = AuthenticationManager.CurrentUser;
					string userState = Request["state"];
					if (!string.IsNullOrEmpty(userState))
					{
						if (userState == (string) Session["antiforgerystate"])
						{
							_code = Request["code"];
							var httpWReq = (HttpWebRequest) WebRequest.Create(
								oauthSyncConfiguration.token_uri);

							var postData = "code=" + _code;
							postData += "&client_id=" + oauthSyncConfiguration.client_id;
							postData += "&client_secret=" + HttpUtility.UrlEncode(oauthSyncConfiguration
											.client_secret); //for office365 the client secret needs to be url encoded
							postData += "&redirect_uri=" + (IsSecureConnection ? "https://" : "http://") +
										Request.Url.Host + "/" + oauthSyncConfiguration.crm_oauth_path;
							postData += "&grant_type=authorization_code";

							var data = Encoding.UTF8.GetBytes(postData);
							httpWReq.Method = "POST";
							httpWReq.ContentType = "application/x-www-form-urlencoded";
							httpWReq.ContentLength = data.Length;

							try
							{
								using (var stream = httpWReq.GetRequestStream())
								{
									stream.Write(data, 0, data.Length);
								}

								var response = (HttpWebResponse) httpWReq.GetResponse();
								var streamTxt = response.GetResponseStream();

								if (streamTxt != null)
								{
									var responseString = new StreamReader(streamTxt).ReadToEnd();
									ExceptionLogger.LogInfo(new CRMException($"OAuth Response: {response}"));

									var obj = (OAuthSyncResponse) LeadManagementHelper.Deserialize(
										responseString, typeof(OAuthSyncResponse));
									if (!obj.Equals(default(OAuthSyncResponse)))
									{
										var success = Action == PageAction.GoogleOAuth
											? await AccountBL.UpdateApplicationUserAsync(
												authenticationToken: currentUser.Token,
												googleSyncEnabled: true,
												googleSyncAccessToken: obj.access_token,
												googleSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in)
													.ToString(CultureInfo.InvariantCulture),
												googleSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token)
													? null
													: obj.refresh_token)

											: await AccountBL.UpdateApplicationUserAsync(
												authenticationToken: currentUser.Token,
												exchangeSyncEnabled: true,
												exchangeSyncAccessToken: obj.access_token,
												exchangeSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in)
													.ToString(CultureInfo.InvariantCulture),
												exchangeSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token)
													? null
													: obj.refresh_token);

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
								ExceptionLogger.LogException(new CRMException(
									$"Getting OAuth Response from {Request.Url.Host} - {currentUser.Token}", ex));
							}

							Session.Remove(userState);
						}
					}
					else
					{
						if (currentUser != null)
						{
							var state = MD5Hasher.GetHash(currentUser.Token);
							Session.Add("antiforgerystate", state);
							//&approval_prompt=force - this parameter should be included to re-prompt the user for consent before obtaining refresh token (if token was lost or something)
							//we should discuss when do we display the button - should we allow user to on/off the feature? .... 
							var authCodeUrl = string.Format(
								@"{0}?client_id={1}&approval_prompt=force&response_type=code&scope={2}&redirect_uri={3}&state={4}&access_type=offline",
								oauthSyncConfiguration.auth_uri,
								oauthSyncConfiguration.client_id,
								oauthSyncConfiguration.scope,
								$"{(IsSecureConnection ? "https://" : "http://")}{Request.Url.Host}/{oauthSyncConfiguration.crm_oauth_path}",
								state
							);
							Response.Redirect(authCodeUrl);
							return;
						}

						ExceptionLogger.LogException(new CRMException("OAuth - User is not logged in"));
					}

					Response.Redirect(!Success ? "/error" : "/profilemanager");
				}
			}));
		}

		private bool IsSecureConnection
		{
			get
			{
				if (Action == PageAction.Office365OAuth)
				{
					return true;
				}

				var protocol = Request.Headers[ProtocolHeader] ?? string.Empty;
				return Request.IsSecureConnection ||
						string.Equals(protocol.Trim(), "https", StringComparison.InvariantCultureIgnoreCase);
			}
		}

		private OAuthSyncConfiguration GetOAuthSyncConfiguration()
		{
			return Action == PageAction.GoogleOAuth
				? LeadManagementHelper.GoogleSyncConfiguration
				: LeadManagementHelper.Office365SyncConfiguration;
		}
	}
}