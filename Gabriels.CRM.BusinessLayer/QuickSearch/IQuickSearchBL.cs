using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IQuickSearchBL
	{
		Task<QuickSearchResult> GetQuickSearchResultAsync(string searchTerm, CancellationToken cancellationToken);
	}
}