using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement
{
	public class OAuth : BasePage
	{
		
		private const string ProtocolHeader = "X-Forwarded-Proto";
		public bool Success;

		public string OAuthType { get; set; }

		public IAccountBL AccountBL { get; set; }
		public IMD5Hasher MD5Hasher { get; set; }

		protected void Page_Load(object sender, EventArgs eventArgs)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				OAuthType = Request["type"];
				if (Action != PageAction.GoogleOAuth && Action != PageAction.Office365OAuth && Action != PageAction.BuysideOAuth)
				{
					ExceptionLogger.LogInfo(new CRMException($"OAuth type not supported: {OAuthType}"));
					return;
				}

				var currentUser = AuthenticationManager.CurrentUser;
				var userState = Request["state"];

				var oAuthSyncConfiguration = await GetOAuthSyncConfiguration(Action);

				if (!string.IsNullOrEmpty(userState))
				{
					if (userState != (string) Session["antiforgerystate"])
					{
						// if state exists, but it's different, someone tries to hack us
						ExceptionLogger.LogInfo(new CRMException(
							$"OAuth Response from {Request.Url.Host} - user's state - {userState} - is different from antiforgerystate - {Session["antiforgerystate"]}"));
					}
					else
					{
						// if state exists, compare it with local one and if it's the same, ask for the token
						var httpWReq = (HttpWebRequest) WebRequest.Create(oAuthSyncConfiguration.token_uri);
						httpWReq.Method = "POST";
						httpWReq.ContentType = "application/x-www-form-urlencoded";

						var encodedPostData = GenerateEncodedPostData(oAuthSyncConfiguration, this.Context, Action);
						httpWReq.ContentLength = encodedPostData.Length;

						try
						{
							using (var stream = httpWReq.GetRequestStream())
							{
								stream.Write(encodedPostData, 0, encodedPostData.Length);
							}

							var response = (HttpWebResponse) httpWReq.GetResponse();
							var streamTxt = response.GetResponseStream();
							if (streamTxt != null)
							{
								var responseString = new StreamReader(streamTxt).ReadToEnd();
								ExceptionLogger.LogInfo(new CRMException($"OAuth Response: {response}"));

								var obj = (OAuthSyncResponse) LeadManagementHelper.Deserialize(responseString, typeof(OAuthSyncResponse));
								if (!obj.Equals(default(OAuthSyncResponse)))
								{
									var success = false;
									switch (Action)
									{
										case PageAction.BuysideOAuth:
										{
											Session.Remove(userState);
											Response.Redirect(GenerateBuySideOAuthLoginUrl(oAuthSyncConfiguration, obj, currentUser));
											
											return;
										}
										case PageAction.GoogleOAuth:
										{
											success = await UpdateApplicationUserAsync(currentUser, obj);
											currentUser.GoogleSyncEnabled = currentUser.GoogleSyncEnabled || success;
											
											break;
										}
										case PageAction.Office365OAuth:
										{
											var exchangeAutoSyncEnabled = (bool) Session["exchangeAutoSyncEnabled"];
											success = await UpdateApplicationUserAsync(currentUser, obj, exchangeAutoSyncEnabled);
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
							Session.Add("exchangeAutoSyncEnabled",
								!string.IsNullOrEmpty(Request["exchangeAutoSyncEnabled"]) &&
								bool.TryParse(Request["exchangeAutoSyncEnabled"], out var exchangeAutoSyncEnabled)
									? exchangeAutoSyncEnabled
									: currentUser.ExchangeAutoSyncEnabled);
						}

						var authCodeUrl = GenerateAuthCodeUrl(oAuthSyncConfiguration, state, this.Context, Action);

						Response.Redirect(authCodeUrl);
						return;
					}

					ExceptionLogger.LogInfo(new CRMException("OAuth - User is not logged in"));
				}

				Response.Redirect(!Success ? "/error" : "/profilemanager");
			}));
		}

		private string GenerateAuthCodeUrl(OAuthSyncConfiguration oAuthSyncConfiguration, string state,
			HttpContext context, PageAction pageAction)
		{
			// &approval_prompt=force - this parameter should be included to re-prompt the user for consent,
			// before obtaining refresh token (if token was lost or something)
			// we should discuss when do we display the button - should we allow user to on/off the feature?
			// BuySide is different!
			var authCodeUrlFormat = @"{0}?client_id={1}&response_type=code&redirect_uri={2}&state={3}";
			var authCodeUrl = string.Format(
				authCodeUrlFormat,
				oAuthSyncConfiguration.auth_uri,
				oAuthSyncConfiguration.client_id,
				$"{AuthenticationManager.GetHttpExtension(IsSecureConnection(context, pageAction))}{Request.Url.Host}/{oAuthSyncConfiguration.crm_oauth_path}",
				state);
			if (pageAction != PageAction.BuysideOAuth)
			{
				authCodeUrl += $"&scope={oAuthSyncConfiguration.scope}&approval_prompt=force&access_type=offline";
			}

			return authCodeUrl;
		}

		private static string GenerateBuySideOAuthLoginUrl(OAuthSyncConfiguration oAuthSyncConfiguration, OAuthSyncResponse obj, ApplicationUser currentUser)
		{
			var oAuthLoginUrlFormat = @"{0}?client_id={1}&oauth_token={2}&reference_user_id={3}&email={4}";
			return string.Format(
				oAuthLoginUrlFormat,
				oAuthSyncConfiguration.sso_uri,
				oAuthSyncConfiguration.client_id,
				obj.access_token,
				currentUser.ReferenceAgentId,
				currentUser.Email);
		}

		private byte[] GenerateEncodedPostData(OAuthSyncConfiguration oAuthSyncConfiguration, HttpContext context, PageAction pageAction)
		{
			var postDataFormat = "code={0}&client_id={1}&client_secret={2}&redirect_uri={3}&grant_type=authorization_code";
			var postData = string.Format(
				postDataFormat,
				Request["code"] ?? string.Empty,
				oAuthSyncConfiguration.client_id,
				/* for office365 the client secret needs to be url encoded */
				HttpUtility.UrlEncode(oAuthSyncConfiguration.client_secret),
				$"{AuthenticationManager.GetHttpExtension(IsSecureConnection(context, pageAction))}{Request.Url.Host}/{oAuthSyncConfiguration.crm_oauth_path}");
			return Encoding.UTF8.GetBytes(postData);
		}

		//TODO: This should be moved to AccountBL eventually...
		private async Task<bool> UpdateApplicationUserAsync(ApplicationUser currentUser, OAuthSyncResponse obj, bool exchangeAutoSyncEnabled)
		{
			return await AccountBL.UpdateApplicationUserAsync(
				authenticationToken: currentUser.Token,
				exchangeSyncEnabled: true,
				exchangeSyncAccessToken: obj.access_token,
				exchangeSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in).ToString(CultureInfo.InvariantCulture),
				exchangeSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token,
				exchangeAutoSyncEnabled: exchangeAutoSyncEnabled);
		}

		//TODO: This should be moved to AccountBL eventually...
		private async Task<bool> UpdateApplicationUserAsync(ApplicationUser currentUser, OAuthSyncResponse obj)
		{
			return await AccountBL.UpdateApplicationUserAsync(
				authenticationToken: currentUser.Token,
				googleSyncEnabled: true,
				googleSyncAccessToken: obj.access_token,
				googleSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in).ToString(CultureInfo.InvariantCulture),
				googleSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token,
				googleSyncEnabledStartDate: DateTime.Now.ToString(CultureInfo.InvariantCulture));
		}

		private bool IsSecureConnection(HttpContext context, PageAction pageAction)
		{
			return pageAction == PageAction.Office365OAuth || context.Request.IsSecureConnection ||
			       string.Equals((context.Request.Headers[ProtocolHeader] ?? string.Empty).Trim(), "https",
				       StringComparison.InvariantCultureIgnoreCase);
		}

		private async Task<OAuthSyncConfiguration> GetOAuthSyncConfiguration(PageAction pageAction)
		{
			switch (pageAction)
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
