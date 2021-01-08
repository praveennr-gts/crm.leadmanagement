using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearch;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IListingSearchTemplatesBL
	{
		Task<IEnumerable<ListingSearchTemplate>> GetListingSearchTemplatesAsync(int? idAlertType);
	}
}