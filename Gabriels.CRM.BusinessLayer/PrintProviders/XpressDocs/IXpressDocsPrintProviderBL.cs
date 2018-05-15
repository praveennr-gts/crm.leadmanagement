using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs
{
	[Intercept(InterceptorService.Security)]
	public interface IXpressDocsPrintProviderBL
	{
		Task<XpressDocsPrintProvider> GetXpressDocsPrintProviderAsync(int idWebsite);
	}
}
