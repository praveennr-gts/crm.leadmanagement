using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Users;

namespace Gabriels.CRM.BusinessLayer.Users
{
	public class UserBL :  BaseBL, IUserBL
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IUserDAL _userDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMD5Hasher _md5Hasher;
		private string _secretKeyListHub = "VdeWMVjARkFfmwar9KqJ3feLXrNrXPNNHXmi";
		private string _urlFormatListHub = "https://app.listhub.com/accounts/sso.action?res&source=PRUNJ&user={0}&time={1}&hash={2}";
		private string _secretKeyCloudCMA = "TiJCsUuRjFLS8j1t0GqKjLo3jVhcZiOQ";
		private string _codeCloudCMA = "kuper_sir";
		private string _urlFormatCloudCMA = "http://cloudcma.com/?mls[code]=kuper_sir&mls[sig]={0}&mls[ts]={1}&mls[user]={2}";
		private string _urlFormatOLR = "http://broker.olr.com/Login.aspx?token={0}";

		public UserBL(IAuthorizationManager authorizationManager, IUserDAL userDAL, IApplicationUserProvider applicationUserProvider, IMD5Hasher md5Hasher)
		{
			_authorizationManager = authorizationManager;
			_userDAL = userDAL;
			_applicationUserProvider = applicationUserProvider;
			_md5Hasher = md5Hasher;
		}

		public UserBL(IAuthorizationManager authorizationManager, IUserDAL userDAL, IApplicationUserProvider applicationUserProvider)
		{
			_authorizationManager = authorizationManager;
			_userDAL = userDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public UserBL(IUserDAL userDAL, IApplicationUserProvider applicationUserProvider)
		{
			_userDAL = userDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed)
		{
			if (!_authorizationManager.IsUserAuthorized(PermissionKey.ManageUsers))
				return null;

			var user = _applicationUserProvider.GetApplicationUser();
			return await _userDAL.GetTempAuthenticationTokenAsync(idAppUserPassed, user.Token);
		}

		public async Task<IDictionary<string, object>> GetRenderContextAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _userDAL.GetRenderContextAsync(user.CurrentContext.IdAppUserContext);
		}

		public async Task<SsoCredentials> GetSsoLoginCredentialsAsync(SsoProvider ssoProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			if (ssoProvider == SsoProvider.CloudCMA)
				return new SsoCredentials
				{
					IsValid = true,
					EmailAddress = user.Email
				};

			var result = await _userDAL.GetSsoLoginCredentialsAsync((int) ssoProvider, user.Token);
			var ssoCredentials = Mapper.Map<SsoCredentials>(result);

			List<string> loginData = new List<string>();
			switch (ssoProvider)
			{
				case SsoProvider.XpressDocs:
					{
						loginData.AddRange(new List<string>
											   {
												   ssoCredentials.CompanyID,
												   ssoCredentials.OfficeID,
												   ssoCredentials.UId,
                                                   ssoCredentials.LastName,
                                                   ssoCredentials.EmailAddress,
                                                   ssoCredentials.OfficeName,
                                                   ssoCredentials.OfficeAddress1,
                                                   ssoCredentials.OfficeCity,
                                                   ssoCredentials.OfficeState,
                                                   ssoCredentials.OfficeZip,
                                                   ssoCredentials.OfficeCountry
											   });
						break;
					}
				case SsoProvider.ToolkitCMA:
					{

						loginData.AddRange(new List<string>
						{
							ssoCredentials.CompanyID,
							ssoCredentials.Login,
							ssoCredentials.UserID,
							ssoCredentials.FirstName,
							ssoCredentials.LastName,
							ssoCredentials.EmailAddress
						});
						break;
					}
				case SsoProvider.ListHub:
					{
						loginData.AddRange(new List<string> { ssoCredentials.UserID });
						break;
					}
				case SsoProvider.DotLoop:
					{
						loginData.AddRange(new List<string> { 
							ssoCredentials.UserID,
							ssoCredentials.EmailAddress,
							ssoCredentials.FirstName,
							ssoCredentials.LastName });
						break;
					}
				case SsoProvider.CloudCMA:
					{
						loginData.AddRange(new List<string> { ssoCredentials.EmailAddress });
						break;
					}
				case SsoProvider.OLR:
					{
						//if null the credentials are invalid
						loginData.AddRange(new List<string> { ssoCredentials.OLRAgentId });
						break;
					}

			}

			if (loginData.Count == 0 || loginData.Where(String.IsNullOrEmpty).ToList().Any())
			{
				ssoCredentials.IsValid = false;
			}

			return ssoCredentials;
		}

		public string GetListHubRedirectUrl(SsoCredentials ssoCredentials)
		{
			try
			{
				string timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
				string s = $"{ssoCredentials.UserID}|{timestamp}|{_secretKeyListHub}";
				byte[] bytes = Encoding.UTF8.GetBytes(s);

				var sha1 = SHA1.Create();
				byte[] hashBytes = sha1.ComputeHash(bytes);
				var sb = new StringBuilder(hashBytes.Length * 2);
				foreach (byte b in hashBytes)
				{
					sb.Append(b.ToString("x2"));
				}
				string hash = sb.ToString();
				return string.Format(_urlFormatListHub, ssoCredentials.UserID, timestamp, hash);

			}
			catch (Exception)
			{
				ssoCredentials.IsValid = false;
			}
			return null;
		}

		public string GetOlrRedirectUrl(SsoCredentials ssoCredentials, string jsonWebToken)
		{
			try
			{
				return string.Format(_urlFormatOLR, jsonWebToken);
			}
			catch (Exception)
			{
				ssoCredentials.IsValid = false;
			}
			return null;
		}

		public string GetCloudCmaRedirectUrl(SsoCredentials ssoCredentials)
		{
			try
			{

				string timestamp = DateTime.Now.ToUniversalTime().ToString("yyyyMMddHHmmss");
				string s = string.Format("{0}:{1}:{2}:{3}", _codeCloudCMA, ssoCredentials.EmailAddress, timestamp, _secretKeyCloudCMA);
				var sid = _md5Hasher.GetHash(s);
				return string.Format(_urlFormatCloudCMA, sid, timestamp, ssoCredentials.EmailAddress);
			}
			catch (Exception)
			{
				ssoCredentials.IsValid = false;
			}
			return null;
		}

		public async Task<string> GetAgentCmsWebsiteUrlAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var website = await _userDAL.GetAgentCmsWebsiteUrlAsync(user.Token);
			if (!string.IsNullOrEmpty(website)) 
				return null;

			var secretKey = "ILkaserHLzposyhelAAsTLSDTtreiSZxMUyr";
			var urlFormat = "{0}/authenticate?idagent={1}-a-{2}&time={3}&passcode={4}";
			var timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
			var s = string.Format("{0}-a-{1}|{2}|{3}", user.Website.IdWebsite, user.IdUser, timestamp, secretKey);

			var md5Hasher = MD5.Create();
			// Convert the input string to a byte array and compute the hash.
			var hashBytes = md5Hasher.ComputeHash(Encoding.Default.GetBytes(s));
			// Create a new StringBuilder to collect the bytes
			// and create a string.
			var sBuilder = new StringBuilder();
			// Loop through each byte of the hashed data 
			// and format each one as a hexadecimal string.
			foreach (var b in hashBytes)
			{
				sBuilder.Append(b.ToString("x2"));
			}

			// Return the hexadecimal string.
			var hash = sBuilder.ToString();
			return string.Format(urlFormat, website, user.Website.IdWebsite, user.IdUser, timestamp, hash);
		}
	}
}
