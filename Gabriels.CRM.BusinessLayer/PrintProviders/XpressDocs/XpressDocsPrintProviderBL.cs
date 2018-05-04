using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs;

namespace Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs
{
	public class XpressDocsPrintProviderBL : BaseBL, IXpressDocsPrintProviderBL
	{
		private readonly IXpressDocsPrintProviderDAL _xpressDocsPrintProviderDAL;

		public async Task<XpressDocsPrintProvider> GetXpressDocsPrintProviderAsync(int idWebsite)
		{
			var xpressDocsPrintProviderInfo = await _xpressDocsPrintProviderDAL.GetXpressDocsPrintProviderInfoByIdWebsiteAsync(idWebsite);

			return mapper.Map<XpressDocsPrintProvider>(xpressDocsPrintProviderInfo);
		}

		public XpressDocsPrintProviderBL(IXpressDocsPrintProviderDAL xpressDocsPrintProviderDAL)
		{
			_xpressDocsPrintProviderDAL = xpressDocsPrintProviderDAL;
		}
	}
}
