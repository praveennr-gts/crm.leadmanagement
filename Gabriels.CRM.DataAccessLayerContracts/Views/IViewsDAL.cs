using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Views;

namespace Gabriels.CRM.DataAccessLayerContracts.Views
{
	[Intercept(InterceptorService.Security)]
	public interface IViewsDAL
	{
		Task<IEnumerable<ViewFeatureFlagsInfo>> GetViewsFeatureFlagsAsync();
	}
}
