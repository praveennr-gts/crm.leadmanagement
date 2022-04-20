using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Sharing
{
	[Intercept(InterceptorService.Security)]
	public interface ISharingDAL
	{
		Task<ShareOptionInfo> GetShareOptionResultAsync(string storedProcedure, object parameters);
		Task<ShareOptionInfo> GetTemplateShareOptionResultAsync(string storedProcedure, object parameters);
	}
}
