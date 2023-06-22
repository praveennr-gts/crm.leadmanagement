using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Dashboard;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Dashboard
{
	[Intercept(InterceptorService.Security)]
	public interface IDashboardDAL
	{
		Task<ActivityTickerInfo> GetActivityTickerCountsAsync(int idAppUserContext);
	}
}
