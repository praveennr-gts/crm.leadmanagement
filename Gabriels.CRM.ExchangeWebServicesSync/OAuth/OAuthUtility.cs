using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.ExchangeWebServicesSync.OAuth
{
	public static class OAuthUtility
	{
		private const string Office365SyncConfigurationVariableName = "Office365SyncConfiguration";
				
		private static T JavascriptDeserialize<T>(string content)
		{
			return (T)new JavaScriptSerializer().Deserialize(content, typeof(T));
		}

		public static async Task<string> GetAccessToken(string refreshToken, AppUser appUser)
		{
			var _enviromentVariablesBL = Container.Resolve<IEnviromentVariablesBL>();
			var oauthSyncConfiguration = JavascriptDeserialize<OAuthSyncConfiguration>(await _enviromentVariablesBL.GetEnvironmentVariableAsync(Office365SyncConfigurationVariableName));
			var _accountBL = Container.Resolve<IAccountBL>();

			HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(oauthSyncConfiguration.token_uri);

			string postData = string.Empty;
			postData += "&client_id=" + oauthSyncConfiguration.client_id;
			postData += "&client_secret=" + HttpUtility.UrlEncode(oauthSyncConfiguration.client_secret); //for office365 the client secret needs to be url encoded
			postData += "&refresh_token=" + refreshToken;
			postData += "&grant_type=refresh_token";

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
					OAuthSyncResponse obj = JavascriptDeserialize<OAuthSyncResponse>(responseString);
					if (!obj.Equals(default(OAuthSyncResponse)))
					{
						// save the new refresh token to DB for continious offline access 
						await _accountBL.UpdateApplicationUserAsync(
								authenticationToken: appUser.AuthenticationToken,
								exchangeSyncAccessToken: obj.access_token,
								exchangeSyncExpirationDate: DateTime.Now.AddSeconds(obj.expires_in)
									.ToString(CultureInfo.InvariantCulture),
								exchangeSyncRefreshToken: string.IsNullOrEmpty(obj.refresh_token)
									? null
									: obj.refresh_token);
						
						return obj.access_token;
					}
				}
			}
			catch (WebException ex)
			{
				ExceptionLogger.LogException(new EWSException(string.Format("GetAccessToken webexception for user {0}", appUser.IdAppUser), ex));
				
				var errorresponse = ((HttpWebResponse)ex.Response);				
				var errorResponseStream = errorresponse.GetResponseStream();
				if (errorResponseStream != null)
				{
					string responseErrorString = new StreamReader(errorResponseStream).ReadToEnd();
					OAuthSyncErrorResponse objErr = JavascriptDeserialize<OAuthSyncErrorResponse>(responseErrorString);
					if (!objErr.Equals(default(OAuthSyncErrorResponse)) && objErr.error == "invalid_grant")
					{
						// we will check for objErr.error == "invalid_grant" and unlink user
						// we need a procedure that will not only unlink but also add error details

						await _accountBL.UpdateApplicationUserAsync(authenticationToken: appUser.AuthenticationToken, exchangeAutoSyncEnabled: false, exchangeSyncEnabled: false);
					}
				}				
				// check the content if needed 
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(string.Format("GetAccessToken error for user {0}", appUser.IdAppUser), ex));
			}

			throw new Exception("GetAccessToken error");
		}
	}
}
