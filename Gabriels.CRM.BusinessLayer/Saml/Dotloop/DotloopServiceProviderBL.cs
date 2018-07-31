using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;
using Microsoft.IdentityModel.Tokens;

namespace Gabriels.CRM.BusinessLayer.Saml.Dotloop
{
	public class DotloopServiceProviderBL : BaseBL, IDotloopServiceProviderBL
	{
		private readonly IDotloopServiceProviderDAL _dotloopServiceProviderDAL;
		private readonly IHttpRequestor _httpRequestor;

		public DotloopServiceProviderBL(IDotloopServiceProviderDAL dotloopServiceProviderDAL, IHttpRequestor httpRequestor)
		{
			_dotloopServiceProviderDAL = dotloopServiceProviderDAL;
			_httpRequestor = httpRequestor;
		}

		public async Task<DotloopServiceProvider> GetServiceProviderByIssuerIdAsync(string issuerId)
		{
			var dotloopServiceProviderInfo = await _dotloopServiceProviderDAL.GetServiceProviderInfoByIssuerIdAsync(issuerId);

			return Mapper.Map<DotloopServiceProvider>(dotloopServiceProviderInfo);
		}

		public async Task<DotloopServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite)
		{
			var dotloopServiceProviderInfo = await _dotloopServiceProviderDAL.GetServiceProviderInfoByIdWebsiteAsync(idWebsite);

			return Mapper.Map<DotloopServiceProvider>(dotloopServiceProviderInfo);
		}

		public async Task<string> GetSessionIdForAuthenticationRequestAsync(DotloopServiceProvider xpressDocsServiceProvider, ApplicationUser applicationUser, AuthnRequestType samlAuthenticationRequest, string relayState)
		{
			// build the saml response
			var samlAuthenticationResponse = await BuildSamlResponseAsync(xpressDocsServiceProvider, applicationUser, samlAuthenticationRequest, relayState);
			ExceptionLogger.LogInfo(new SamlException(samlAuthenticationResponse));

			// get the contents returned from the saml authentication response returned to the service provider
			var samlAuthResponse = await _httpRequestor.GetPostResponseContentsAsync(samlAuthenticationRequest.AssertionConsumerServiceURL, samlAuthenticationResponse);
			ExceptionLogger.LogInfo(new SamlException(string.Format("Saml authentication response: {0}", samlAuthResponse)));

			var sessionIdMatch = new Regex("name=\"rl_xd_session\" value=\"(?<sessionid>.+?)\"").Match(samlAuthResponse);

			// check if the session was found in the response
			if (!sessionIdMatch.Success)
			{
				throw new SecurityTokenValidationException("No session id found in the SSO response.");
			}

			return sessionIdMatch.Groups["sessionid"].Value;
		}

		private async Task<DotloopServiceProviderUser> GetServiceProviderUserInfoAsync(DotloopServiceProvider xpressDocsServiceProvider, int idAppUserContext)
		{
			var dotloopServiceProviderUserInfo = await _dotloopServiceProviderDAL.GetServiceProviderUserInfoAsync(xpressDocsServiceProvider.IdServiceProvider, idAppUserContext);

			return Mapper.Map<DotloopServiceProviderUser>(dotloopServiceProviderUserInfo);
		}

		private async Task<string> BuildSamlResponseAsync(DotloopServiceProvider dotloopServiceProvider, ApplicationUser applicationUser, AuthnRequestType samlAuthenticationRequest, string relayState)
		{
			var xpressDocsUserDetails = await GetServiceProviderUserInfoAsync(dotloopServiceProvider, applicationUser.CurrentContext.IdAppUserContext);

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
