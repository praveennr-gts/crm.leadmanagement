using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.PrintProviders.XpressDocs;

namespace Gabriels.CRM.DataAccessLayerContracts.PrintProviders.XpressDocs
{
	[Intercept(InterceptorService.Security)]
	public interface IXpressDocsPrintProviderDAL
	{
		Task<XpressDocsPrintProviderInfo> GetXpressDocsPrintProviderInfoByIdWebsiteAsync(int idWebsite);
	}
}
