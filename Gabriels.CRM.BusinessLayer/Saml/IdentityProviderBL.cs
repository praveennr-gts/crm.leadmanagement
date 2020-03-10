using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	public class IdentityProviderBL : BaseBL, IIdentityProviderBL
	{
		private const string ServiceProviderEntityId = "gts-xcelerate-sp-generic";

		private readonly IIdentityProviderDAL _identityProviderDAL;

		public IdentityProviderBL(IIdentityProviderDAL identityProviderDAL)
		{
			_identityProviderDAL = identityProviderDAL;
		}

		public async Task<IdentityProvider> GetIdentityProviderInfoByIdWebsiteAsync(int idWebsite)
		{
			return Mapper.Map<IdentityProvider>(await _identityProviderDAL.GetIdentityProviderInfoByIdWebsiteAsync(idWebsite));
		}
	}
}
