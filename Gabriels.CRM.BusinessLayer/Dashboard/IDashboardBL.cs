using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Dashboard;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Dashboard
{
	[Intercept(InterceptorService.Security)]
	public interface IDashboardBL
	{
		Task<ActivityTicker> GetActivityTickerCountsAsync();
	}
}
