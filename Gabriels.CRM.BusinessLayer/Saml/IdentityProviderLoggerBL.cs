using Gabriels.CRM.DataAccessLayerContracts.Saml;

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
		public void LogLoginRequest(int idAppUser, int identityProviderId)
		{
			_identityProviderLoggerDAL.LogLoginRequest(idAppUser, identityProviderId);
		}
	}
}
