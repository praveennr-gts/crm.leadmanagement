using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IQuickSearcherFactory
	{
		ISearcher GetSearcher(string typeName);
	}
}
