using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs
{
	public class XpressDocsPrintProviderBL : BaseBL, IXpressDocsPrintProviderBL
	{
		private readonly IXpressDocsPrintProviderDAL _xpressDocsPrintProviderDAL;

		public XpressDocsPrintProviderBL(IXpressDocsPrintProviderDAL xpressDocsPrintProviderDAL)
		{
			_xpressDocsPrintProviderDAL = xpressDocsPrintProviderDAL;
		}

		public async Task<XpressDocsPrintProvider> GetXpressDocsPrintProviderAsync(int idWebsite)
		{
			var xpressDocsPrintProviderInfo = await _xpressDocsPrintProviderDAL.GetXpressDocsPrintProviderInfoByIdWebsiteAsync(idWebsite);

			return Mapper.Map<XpressDocsPrintProvider>(xpressDocsPrintProviderInfo);
		}
	}
}
