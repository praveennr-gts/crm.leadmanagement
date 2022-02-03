using Gabriels.CRM.ExchangeWebServicesSync.OAuth;
using Microsoft.Exchange.WebServices.Data;
using System;
using System.Linq;
using System.Net;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System.Threading.Tasks;

namespace Gabriels.CRM.ExchangeWebServicesSync
{

	public static class Service
	{
		private static ExchangeService ServiceCache = null;

		private static CredentialElementCollection CredentialElementCollection = null;
		
		public static CredentialElementCollection Credentials
		{
			//get { return credentialElementCollection; }
			set { CredentialElementCollection = value; }
		}

		//static ExchangeService service = Service.ConnectToService(UserData.GetCredentialData(), new TraceListener());
		static Service()
		{
			CertificateCallback.Initialize();
		}

		private static bool RedirectionUrlValidationCallback(string RedirectionUrl)
		{
			// The default for the validation callback is to reject the URL.
			bool result = false;

			Uri redirectionUri = new Uri(RedirectionUrl);

			if (redirectionUri.Scheme == "https")
			{
				result = true;
			}

			return result;
		}

		public static async Task<ExchangeService> ConnectToService(AppUser appUser, ITraceListener Listener)
		{
			if (ServiceCache != null) return ServiceCache;

			CredentialElement data = null;
			if (Base.SyncProviderType == SyncProviderType.ExchangeOffice365)
			{
				if (appUser.ExchangeSyncEnabled)
				{
					if (appUser.UseTokenAuthentication)
					{
						data = CredentialElementCollection.FirstOrDefault(S => ((S.IdAccount == appUser.IdAccount || S.IdAccount == 0) && S.IdAccountGroup == appUser.IdAccountGroup));
						if (data == null)
						{
							data = CredentialElementCollection.FirstOrDefault(S => S.IdAccount == 0 && S.IdAccountGroup == 0);
						}
					}
					else
					{
						data = CredentialElementCollection.FirstOrDefault(S => (S.IdAccount == appUser.IdAccount || S.IdAccount == 0) && S.IdAccountGroup == appUser.IdAccountGroup);
					}

					if (data == null)
					{
						return null;
					}

					ServiceCache = await ConnectToExchangeOffice365Service(appUser, data, Listener);
				}
			}
			else
			{
				if (appUser.ExchangeServerSyncEnabled)
				{
					ServiceCache = ConnectToExchangeServerService(appUser, Listener);
				}
			}
			
			return ServiceCache;
		}
		private static async Task<ExchangeService> ConnectToExchangeOffice365Service(AppUser appUser, CredentialElement CredentialData, ITraceListener Listener)
		{
			try
			{
				TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(CredentialData.TimeZoneName);

				ExchangeService service = new ExchangeService(CredentialData.ExchangeVersion, tz);

				if (Listener != null)
				{
					service.TraceListener = Listener;
					service.TraceFlags = TraceFlags.All;
					service.TraceEnabled = true;
				}

				service.Credentials = await GetExchangeCredentials(appUser, CredentialData);

				service.Url = GetExchangeUri(appUser, CredentialData);

				if (!appUser.UseTokenAuthentication)
				{
					service.ImpersonatedUserId = new ImpersonatedUserId(ConnectingIdType.SmtpAddress, appUser.Email);

					if (service.RequestedServerVersion == ExchangeVersion.Exchange2013_SP1)
					{
						if (service.HttpHeaders.ContainsKey("X-AnchorMailbox"))
						{
							service.HttpHeaders.Remove("X-AnchorMailbox");
						}
						service.HttpHeaders.Add("X-AnchorMailbox", appUser.Email);
					}
				}
				
				return service;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Integration Service.ConnectToService  Error", ex));
			}
			return null;
		}

		private static async Task<ExchangeCredentials> GetExchangeCredentials(AppUser appUser, CredentialElement CredentialData)
		{
			if (appUser.UseTokenAuthentication)
			{
				string accessToken = await OAuthUtility.GetAccessToken(appUser.ExchangeSyncRefreshToken, appUser);

				return new OAuthCredentials(accessToken);
			}
			else
			{
				if (CredentialData.UseNetworkCredentials)
				{
					return new NetworkCredential(CredentialData.EmailAddress, CredentialData.SecurePassword);

				}
				else
				{
					return new WebCredentials(new NetworkCredential(CredentialData.EmailAddress, CredentialData.SecurePassword));
				}
			}
		}

		private static Uri GetExchangeUri(AppUser appUser, CredentialElement CredentialData)
		{
			return appUser.UseTokenAuthentication
					? new Uri(string.Format(Base.EWSDefaultUrl, CredentialData.ServerName))
					: CredentialData.AutodiscoverUrl;
		}

		private static ExchangeService ConnectToExchangeServerService(AppUser appUser, ITraceListener Listener)
		{
			try
			{
				ExchangeService service = new ExchangeService();

				if (Listener != null)
				{
					service.TraceListener = Listener;
					service.TraceFlags = TraceFlags.All;
					service.TraceEnabled = true;
				}

				service.Credentials = new WebCredentials(appUser.ExchangeServerLogin, appUser.ExchangeServerPassword);

				service.Url = new Uri(string.Format(Base.EWSDefaultUrl, appUser.ExchangeServer));

				return service;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException("Integration Service.ConnectToExchangeServerService  Error", ex));
			}
			return null;
		}
	}
}



