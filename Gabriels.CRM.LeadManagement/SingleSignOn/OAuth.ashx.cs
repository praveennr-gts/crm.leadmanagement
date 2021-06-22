using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Logging;
using LeadManagement.Base;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.SingleSignOn
{
	/// <summary>
	/// Summary description for OAuth
	/// </summary>
	public class OAuth : BaseHttpTaskAsyncHandler, IRequiresSessionState
	{
		private const string AntiForgeryState = "antiforgerystate";
		private const string ProtocolHeader = "X-Forwarded-Proto";

		public IAccountBL AccountBL { get; set; }
		public IConfigurationBL ConfigurationBL { get; set; }
		public IMD5Hasher MD5Hasher { get; set; }

		public string OAuthType { get; set; }

		public bool Success { get; set; }

		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			PageAction pageAction = GetPageAction(context);
			OAuthType = context.Request["type"];
			if (pageAction != PageAction.GoogleOAuth && pageAction != PageAction.Office365OAuth && pageAction != PageAction.BuysideOAuth)
			{
				ExceptionLogger.LogInfo(new CRMException($"OAuth type not supported: {OAuthType}"));
				return;
			}

			var currentUser = AuthenticationManager.CurrentUser;
			var userState = context.Request["state"];

			var oAuthSyncConfiguration = await GetOAuthSyncConfiguration(pageAction);

			if (!string.IsNullOrEmpty(userState))
			{
				if (userState != (string)context.Session[AntiForgeryState])
				{
					// if state exists, but it's different, someone tries to hack us
					ExceptionLogger.LogInfo(new CRMException(
						$"OAuth Response from {context.Request.Url.Host} - user's state - {userState} - is different from {AntiForgeryState} - {context.Session[AntiForgeryState]}"));
				}
				else
				{
					// if state exists, compare it with local one and if it's the same, ask for the token
					var httpWReq = (HttpWebRequest)WebRequest.Create(oAuthSyncConfiguration.token_uri);
					httpWReq.Method = "POST";
					httpWReq.ContentType = "application/x-www-form-urlencoded";

					var encodedPostData = GenerateEncodedPostData(oAuthSyncConfiguration, context, pageAction);
					httpWReq.ContentLength = encodedPostData.Length;

					try
					{
						using (var stream = httpWReq.GetRequestStream())
						{
							await stream.WriteAsync(encodedPostData, 0, encodedPostData.Length);
						}

						var response = (HttpWebResponse)httpWReq.GetResponse();
						var streamTxt = response.GetResponseStream();
						if (streamTxt != null)
						{
							var responseString = await new StreamReader(streamTxt).ReadToEndAsync();
							ExceptionLogger.LogInfo(new CRMException($"OAuth Response: {response}"));

							var obj = (OAuthSyncResponse)LeadManagementHelper.Deserialize(responseString, typeof(OAuthSyncResponse));
							if (!obj.Equals(default(OAuthSyncResponse)))
							{
								var success = false;
								switch (pageAction)
								{
									case PageAction.BuysideOAuth:
										{
											context.Session.Remove(userState);
											context.Response.Redirect(GenerateBuySideOAuthLoginUrl(oAuthSyncConfiguration, obj, currentUser));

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
											var exchangeAutoSyncEnabled = (bool)context.Session["exchangeAutoSyncEnabled"];
											success = await UpdateApplicationUserAsync(currentUser, obj, exchangeAutoSyncEnabled);
											currentUser.ExchangeSyncEnabled = currentUser.ExchangeSyncEnabled || success;
											currentUser.ExchangeAutoSyncEnabled = success ? exchangeAutoSyncEnabled : currentUser.ExchangeAutoSyncEnabled;
											context.Session.Remove("exchangeAutoSyncEnabled");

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
							$"Getting OAuth Response from {context.Request.Url.Host} - {currentUser.Token}", ex));
					}

					context.Session.Remove(userState);
				}
			}
			else
			{
				// if state is missing, them do new authentication request
				if (currentUser != null)
				{
					var state = MD5Hasher.GetHash(currentUser.Token);
					context.Session.Add(AntiForgeryState, state);

					if (pageAction == PageAction.Office365OAuth)
					{
						context.Session.Add("exchangeAutoSyncEnabled",
							!string.IsNullOrEmpty(context.Request["exchangeAutoSyncEnabled"]) &&
							bool.TryParse(context.Request["exchangeAutoSyncEnabled"], out var exchangeAutoSyncEnabled)
								? exchangeAutoSyncEnabled
								: currentUser.ExchangeAutoSyncEnabled);
					}

					var authCodeUrl = GenerateAuthCodeUrl(oAuthSyncConfiguration, state, context, pageAction);

					context.Response.Redirect(authCodeUrl);
					return;
				}

				ExceptionLogger.LogInfo(new CRMException("OAuth - User is not logged in"));
			}

			context.Response.Redirect(!Success ? "/error" : "/profilemanager");
		}

		private string GenerateAuthCodeUrl(OAuthSyncConfiguration oAuthSyncConfiguration, string state,
			HttpContext context, PageAction pageAction)
		{
			// &approval_prompt=force - this parameter should be included to re-prompt the user for consent,
			// before obtaining refresh token (if token was lost or something)
			// we should discuss when do we display the button - should we allow user to on/off the feature?
			// BuySide is different!
			const string authCodeUrlFormat = @"{0}?client_id={1}&response_type=code&redirect_uri={2}&state={3}";
			var authCodeUrl = string.Format(
				authCodeUrlFormat,
				oAuthSyncConfiguration.auth_uri,
				oAuthSyncConfiguration.client_id,
				$"{AuthenticationManager.GetHttpExtension(IsSecureConnection(context, pageAction))}{context.Request.Url.Host}/{oAuthSyncConfiguration.crm_oauth_path}",
				state);
			if (pageAction != PageAction.BuysideOAuth)
			{
				authCodeUrl += $"&scope={oAuthSyncConfiguration.scope}&approval_prompt=force&access_type=offline";
			}

			return authCodeUrl;
		}

		private static string GenerateBuySideOAuthLoginUrl(OAuthSyncConfiguration oAuthSyncConfiguration, OAuthSyncResponse obj, ApplicationUser currentUser)
		{
			const string oAuthLoginUrlFormat = @"{0}?client_id={1}&oauth_token={2}&reference_user_id={3}&email={4}";
			return string.Format(
				oAuthLoginUrlFormat,
				oAuthSyncConfiguration.sso_uri,
				oAuthSyncConfiguration.client_id,
				obj.access_token,
				currentUser.ReferenceAgentId,
				currentUser.Email);
		}

		private byte[] GenerateEncodedPostData(OAuthSyncConfiguration oAuthSyncConfiguration, HttpContext context,
			PageAction pageAction)
		{
			const string postDataFormat = "code={0}&client_id={1}&client_secret={2}&redirect_uri={3}&grant_type=authorization_code";
			var postData = string.Format(
				postDataFormat,
				context.Request["code"] ?? string.Empty,
				oAuthSyncConfiguration.client_id,
				/* for office365 the client secret needs to be url encoded */
				HttpUtility.UrlEncode(oAuthSyncConfiguration.client_secret),
				$"{AuthenticationManager.GetHttpExtension(IsSecureConnection(context, pageAction))}{context.Request.Url.Host}/{oAuthSyncConfiguration.crm_oauth_path}");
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

		private static PageAction GetPageAction(HttpContext context)
		{
			if(!context.Request.QueryString.HasKeys() || string.IsNullOrEmpty(context.Request.QueryString["action"]))
			{
				return PageAction.Logout;
			}

			switch (context.Request.QueryString["action"])
			{
				case "GoogleOAuth":
					return PageAction.GoogleOAuth;
				case "Office365OAuth":
					return PageAction.Office365OAuth;
				case "BuySideOAuth":
					return PageAction.BuysideOAuth;
				default:
					return PageAction.Logout;
			}
		}
	}
}
