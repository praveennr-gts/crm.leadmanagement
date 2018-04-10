using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Base;

namespace Gabriels.CRM.DataAccessLayerContracts.TimeZone
{
	[Intercept(InterceptorService.Security)]
	public interface ITimeZoneDAL : IDataAccessLayer<TimeZoneInfo, int>
	{
		Task<IEnumerable<TimeZoneInfo>> GetTimeZoneInfoByUser(int idUser);
	}
}
