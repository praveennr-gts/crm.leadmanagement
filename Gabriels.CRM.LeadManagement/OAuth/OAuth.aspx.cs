using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement
{
	public class OAuth : BasePage
	{
		private string _code = string.Empty;
		private const string ProtocolHeader = "X-Forwarded-Proto";
		public bool Success;

		public string OAuthType { get; set; }

		public bool? exchangeFolderEnabled { get; set; }

		public IAccountBL AccountBL { get; set; }
		public IMD5Hasher MD5Hasher { get; set; }

		protected void Page_Load(object sender, EventArgs eventArgs)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				OAuthType = Request["type"];
				if (Action != PageAction.GoogleOAuth &&
					Action != PageAction.Office365OAuth &&
					Action != PageAction.BuysideOAuth)
				{
					ExceptionLogger.LogInfo(new CRMException($"OAuth type not supported: {OAuthType}"));
					return;
				}

				var oauthSyncConfiguration = await GetOAuthSyncConfiguration();
				var currentUser = AuthenticationManager.CurrentUser;
				var userState = Request["state"];
				if (!string.IsNullOrEmpty(userState))
				{
					// if state exists, compare it with local one and if it's the same, ask for the token
					if (userState == (string)Session["antiforgerystate"])
					{
						_code = Request["code"];
						var httpWReq = (HttpWebRequest)WebRequest.Create(oauthSyncConfiguration.token_uri);
						httpWReq.Method = "POST";
						httpWReq.ContentType = "application/x-www-form-urlencoded";

						var postData = string.Format(
							"code={0}&client_id={1}&client_secret={2}&redirect_uri={3}&grant_type=authorization_code",
							_code,
							oauthSyncConfiguration.client_id,
							/*for office365 the client secret needs to be url encoded*/
							HttpUtility.UrlEncode(oauthSyncConfiguration.client_secret),
							$"{AuthenticationManager.GetHttpExtension(IsSecureConnection)}{Request.Url.Host}/{oauthSyncConfiguration.crm_oauth_path}");
						var encodedPostData = Encoding.UTF8.GetBytes(postData);
						httpWReq.ContentLength = encodedPostData.Length;

						try
						{
							using (var stream = httpWReq.GetRequestStream())
							{
								stream.Write(encodedPostData, 0, encodedPostData.Length);
							}

							var response = (HttpWebResponse)httpWReq.GetResponse();
							var streamTxt = response.GetResponseStream();
							if (streamTxt != null)
							{
								var responseString = new StreamReader(streamTxt).ReadToEnd();
								ExceptionLogger.LogInfo(new CRMException($"OAuth Response: {response}"));

								var obj = (OAuthSyncResponse)LeadManagementHelper.Deserialize(responseString,
									typeof(OAuthSyncResponse));
								if (!obj.Equals(default(OAuthSyncResponse)))
								{
									var success = false;
									switch (Action)
									{
										case PageAction.BuysideOAuth:
											{
												var loginUrl = string.Format(
													@"{0}?client_id={1}&oauth_token={2}&reference_user_id={3}&email={4}",
													oauthSyncConfiguration.sso_uri,
													oauthSyncConfiguration.client_id,
													obj.access_token,
													currentUser.ReferenceAgentId,
													currentUser.Email);
												Session.Remove(userState);
												Response.Redirect(loginUrl);
												return;
											}
										case PageAction.GoogleOAuth:
											{
												success = await AccountBL.UpdateApplicationUserAsync(
													authenticationToken: currentUser.Token,
													googleSyncEnabled: true,
													googleSyncAccessToken: obj.access_token,
													googleSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in)
														.ToString(CultureInfo.InvariantCulture),
													googleSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token)
														? null
														: obj.refresh_token,
													googleSyncEnabledStartDate: DateTime.Now.ToString(CultureInfo.InvariantCulture));
												currentUser.GoogleSyncEnabled = currentUser.GoogleSyncEnabled || success;
												break;
											}
										case PageAction.Office365OAuth:
											{
												bool exchangeAutoSyncEnabled = (bool)Session["exchangeAutoSyncEnabled"];
												success = await AccountBL.UpdateApplicationUserAsync(
													authenticationToken: currentUser.Token,
													exchangeSyncEnabled: true,
													exchangeSyncAccessToken: obj.access_token,
													exchangeSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in)
														.ToString(CultureInfo.InvariantCulture),
													exchangeSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token)
														? null
														: obj.refresh_token,
													exchangeAutoSyncEnabled: exchangeAutoSyncEnabled);
												currentUser.ExchangeSyncEnabled = currentUser.ExchangeSyncEnabled || success;
												currentUser.ExchangeAutoSyncEnabled = success ? exchangeAutoSyncEnabled : currentUser.ExchangeAutoSyncEnabled;
												
												Session.Remove("exchangeAutoSyncEnabled");

												break;
											}
									}

									Success = Success || success;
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
					else
					{
						// if state exists, but it's different, someone tries to hack us
						ExceptionLogger.LogInfo(new CRMException(
							$"OAuth Response from {Request.Url.Host} - user's state - {userState} - is different from antiforgerystate - {Session["antiforgerystate"]}"));
					}
				}
				else
				{
					// if state is missing, them do new authentication request
					if (currentUser != null)
					{
						var state = MD5Hasher.GetHash(currentUser.Token);
						Session.Add("antiforgerystate", state);

						if (Action == PageAction.Office365OAuth)
                        {
							bool exchangeAutoSyncEnabled;

							if (!String.IsNullOrEmpty(Request["exchangeAutoSyncEnabled"]) && bool.TryParse(Request["exchangeAutoSyncEnabled"], out exchangeAutoSyncEnabled))
							{
								Session.Add("exchangeAutoSyncEnabled", exchangeAutoSyncEnabled);
							}
							else
                            {
								Session.Add("exchangeAutoSyncEnabled", currentUser.ExchangeAutoSyncEnabled);
							}

						}
							
						
						// &approval_prompt=force - this parameter should be included to re-prompt the user for consent,
						// before obtaining refresh token (if token was lost or something)
						// we should discuss when do we display the button - should we allow user to on/off the feature?
						// BuySide is different!
						var authCodeUrl = string.Format(
							@"{0}?client_id={1}&response_type=code&redirect_uri={2}&state={3}",
							oauthSyncConfiguration.auth_uri,
							oauthSyncConfiguration.client_id,
							$"{AuthenticationManager.GetHttpExtension(IsSecureConnection)}{Request.Url.Host}/{oauthSyncConfiguration.crm_oauth_path}",
							state);
						if (Action != PageAction.BuysideOAuth)
						{
							authCodeUrl += $"&scope={oauthSyncConfiguration.scope}&approval_prompt=force&access_type=offline";
						}

						Response.Redirect(authCodeUrl);
						return;
					}

					ExceptionLogger.LogInfo(new CRMException("OAuth - User is not logged in"));
				}

				Response.Redirect(!Success ? "/error" : "/profilemanager");
			}));
		}

		private bool IsSecureConnection
			=> Action == PageAction.Office365OAuth || Request.IsSecureConnection ||
				string.Equals((Request.Headers[ProtocolHeader] ?? string.Empty).Trim(), "https",
					StringComparison.InvariantCultureIgnoreCase);

		private async Task<OAuthSyncConfiguration> GetOAuthSyncConfiguration()
		{
			switch (Action)
			{
				case PageAction.BuysideOAuth:
					return LeadManagementHelper.BuySideSSOConfiguration;
				case PageAction.GoogleOAuth:
					return (OAuthSyncConfiguration)LeadManagementHelper.Deserialize(
						await ConfigurationBL.GetGoogleSyncConfigurationAsync(),
						typeof(OAuthSyncConfiguration));
				default:
					return (OAuthSyncConfiguration)LeadManagementHelper.Deserialize(
						await ConfigurationBL.GetOffice365SyncConfigurationAsync(),
						typeof(OAuthSyncConfiguration));
			}
		}
	}
}