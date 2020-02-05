using Gabriels.CRM.DataAccessLayerContracts.Saml;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class IdentityProviderLoggerBL: IIdentityProviderLoggerBL
	{
		private readonly IIdentityProviderLoggerDAL _identityProviderLoggerDAL;
		
		public IdentityProviderLoggerBL(IIdentityProviderLoggerDAL identityProviderLoggerDAL)
		{
			_identityProviderLoggerDAL = identityProviderLoggerDAL;
		}

		/// <inheritdoc />
		public async Task LogLoginRequest(int idAppUser, int identityProviderId)
		{
			await _identityProviderLoggerDAL.LogLoginRequest(idAppUser, identityProviderId);
		}
	}
}
