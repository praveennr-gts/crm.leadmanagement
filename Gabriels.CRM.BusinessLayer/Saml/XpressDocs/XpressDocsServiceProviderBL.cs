using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs;
using Microsoft.IdentityModel.Tokens;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	public class XpressDocsServiceProviderBL : BaseBL, IXpressDocsServiceProviderBL
	{
		private readonly IXpressDocsServiceProviderDAL _xpressDocsServiceProviderDAL;
		private readonly IHttpBL _httpBL;

		public XpressDocsServiceProviderBL(IXpressDocsServiceProviderDAL xpressDocsServiceProviderDAL, IHttpBL httpBL)
		{
			_xpressDocsServiceProviderDAL = xpressDocsServiceProviderDAL;
			_httpBL = httpBL;
		}
		
		public async Task<XpressDocsServiceProvider> GetServiceProviderByIssuerIdAsync(string issuerId)
		{
			var xpressDocsServiceProviderInfo = await _xpressDocsServiceProviderDAL.GetServiceProviderInfoByIssuerIdAsync(issuerId);

			return mapper.Map<XpressDocsServiceProvider>(xpressDocsServiceProviderInfo);
		}

		public async Task<XpressDocsServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite)
		{
			var xpressDocsServiceProviderInfo = await _xpressDocsServiceProviderDAL.GetServiceProviderInfoByIdWebsiteAsync(idWebsite);

			return mapper.Map<XpressDocsServiceProvider>(xpressDocsServiceProviderInfo);
		}

		public async Task<string> GetSessionIdForAuthenticationRequest(XpressDocsServiceProvider xpressDocsServiceProvider, ApplicationUser applicationUser, AuthnRequestType samlAuthenticationRequest, string relayState)
		{
			// build the saml response
			var samlAuthenticationResponse = await BuildSamlResponseAsync(xpressDocsServiceProvider, applicationUser, samlAuthenticationRequest, relayState);
			ExceptionLogger.LogInfo(new SamlException(samlAuthenticationResponse));

			// get the contents returned from the saml authentication response returned to the service provider
			var samlAuthResponse = await _httpBL.GetPostResponseContentsAsync(samlAuthenticationRequest.AssertionConsumerServiceURL, samlAuthenticationResponse);
			ExceptionLogger.LogInfo(new SamlException(string.Format("Saml authentication response: {0}", samlAuthResponse)));

			var sessionIdMatch = new Regex("name=\"rl_xd_session\" value=\"(?<sessionid>.+?)\"").Match(samlAuthResponse);

			// check if the session was found in the response
			if (!sessionIdMatch.Success || !sessionIdMatch.Groups["sessionid"].Success || string.IsNullOrEmpty(sessionIdMatch.Groups["sessionid"].Value))
			{
				throw new SecurityTokenValidationException("No session id found in the SSO response.");
			}

			return sessionIdMatch.Groups["sessionid"].Value;
		}

		private async Task<XpressDocsServiceProviderUser> GetServiceProviderUserInfoAsync(XpressDocsServiceProvider xpressDocsServiceProvider, int idAppUserContext)
		{
			var xpressDocsServiceProviderUserInfo = await _xpressDocsServiceProviderDAL.GetServiceProviderUserInfoAsync(xpressDocsServiceProvider.IdServiceProvider, idAppUserContext);

			return mapper.Map<XpressDocsServiceProviderUser>(xpressDocsServiceProviderUserInfo);
		}

		private async Task<string> BuildSamlResponseAsync(XpressDocsServiceProvider xpressDocsServiceProvider, ApplicationUser applicationUser, AuthnRequestType samlAuthenticationRequest, string relayState)
		{
			var xpressDocsUserDetails = await GetServiceProviderUserInfoAsync(xpressDocsServiceProvider, applicationUser.CurrentContext);

			var attributes = new Dictionary<string, string>
			{
				{"UserID", xpressDocsUserDetails.UserId},
		        {"EmailAddress", xpressDocsUserDetails.UserExists ? xpressDocsUserDetails.Email : applicationUser.Email},
		        {"OfficeId", xpressDocsUserDetails.OfficeId},
		        {"Role", xpressDocsUserDetails.Role},

		        // attributes required for creating a new user when the user doesn't already exist on XD side
		        {"FirstName", applicationUser.FirstName},
				{"LastName", applicationUser.LastName},
				{"OfficeName", xpressDocsUserDetails.OfficeName},
				{"OfficeAddress1", xpressDocsUserDetails.OfficeAddress1},
				{"OfficeAddress2", xpressDocsUserDetails.OfficeAddress2},
				{"OfficeCity", xpressDocsUserDetails.OfficeCity},
				{"OfficeState", xpressDocsUserDetails.OfficeState},
				{"OfficeZip", xpressDocsUserDetails.OfficeZip},
				{"OfficePhone", xpressDocsUserDetails.OfficePhone}
			};

			var samlResponse = SAML20Assertion.CreateSAML20Response(samlAuthenticationRequest.ID, samlAuthenticationRequest.Issuer.Value, 5, string.Empty, xpressDocsUserDetails.UserId, samlAuthenticationRequest.AssertionConsumerServiceURL, attributes);

			return string.Format("SAMLResponse={0}&RelayState={1}", HttpUtility.UrlEncode(samlResponse), relayState);
		}
	}
}
