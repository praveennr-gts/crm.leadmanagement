using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IQuickSearchersProvider
	{
		Task<Dictionary<string, Task<IEnumerable<QuickSearchResultItem>>>> GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(string searchTerm, CancellationToken cancellationToken);
	}
}