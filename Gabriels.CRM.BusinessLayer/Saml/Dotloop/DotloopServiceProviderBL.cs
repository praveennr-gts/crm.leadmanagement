using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop;

namespace Gabriels.CRM.BusinessLayer.Saml.Dotloop
{
	public class DotloopServiceProviderBL : BaseBL, IDotloopServiceProviderBL
	{
		private readonly IDotloopServiceProviderDAL _dotloopServiceProviderDAL;

		public DotloopServiceProviderBL(IDotloopServiceProviderDAL dotloopServiceProviderDAL)
		{
			_dotloopServiceProviderDAL = dotloopServiceProviderDAL;
		}

		public async Task<DotloopServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite)
		{
			var dotloopServiceProviderInfo = await _dotloopServiceProviderDAL.GetServiceProviderInfoByIdWebsiteAsync(idWebsite);

			return Mapper.Map<DotloopServiceProvider>(dotloopServiceProviderInfo);
		}
	}
}
