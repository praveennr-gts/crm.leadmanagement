using System;

using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.ExchangeWebServicesSync.OAuth
{
	public static class OAuthUtility
	{
		private const string Office365SyncConfigurationVariableName = "Office365SyncConfiguration";
		private static string GetEnvironmentVariable(string VariableName = Office365SyncConfigurationVariableName)
		{
			try
			{
				//TODO: refactor DB Permissions
				var reader = DbHelperSQL.ExecuteReader(String.Format("SELECT dbo.udf_CRM_GetEnvironmentVariable('{0}') AS Result",
														 VariableName));

				if (reader.HasRows)
				{
					while (reader.Read())
					{
						return reader.GetString(0);
					}
				}
				else
				{
					ExceptionLogger.LogException(new EWSException(String.Format("GetEnvironmentVariable [{0}]", VariableName)));
				}
				reader.Close();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(String.Format("GetEnvironmentVariable [{0}]", VariableName), ex));
			}

			return null;
		}

		private static T JavascriptDeserialize<T>(string content)
		{
			return (T)new JavaScriptSerializer().Deserialize(content, typeof(T));
		}

		public static string GetAccessToken(string refreshToken, AppUser appUser)
		{
			var oauthSyncConfiguration = JavascriptDeserialize<OAuthSyncConfiguration>(GetEnvironmentVariable(Office365SyncConfigurationVariableName));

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
						return obj.access_token;
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new EWSException(string.Format("GetAccessToken error for user {0}", appUser.IdAppUser), ex));
			}

			throw new Exception("GetAccessToken error");
		}
	}
}
