using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IListingSearchFilters
	{
		KeyValuePair<string, string> ToXml(string jsonFilters);

		string ToJson(string xmlFilters);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFilters(int idAccountGroup, int idWebsite);

	}
}
