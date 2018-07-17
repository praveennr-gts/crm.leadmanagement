using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;

namespace Gabriels.CRM.DataAccessLayerContracts.QuickSearch
{
	[Intercept(InterceptorService.Security)]
	public interface IQuickSearchConfigurationDAL
	{
		Task<QuickSearchConfigurationInfo> GetQuickSearchConfigurationAsync(int idWebsite);
	}
}
