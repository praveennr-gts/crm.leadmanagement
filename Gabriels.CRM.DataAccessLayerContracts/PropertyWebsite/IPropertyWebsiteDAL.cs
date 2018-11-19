using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;

namespace Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteDAL
	{
		Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing);
	}
}