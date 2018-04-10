using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.TimeZone;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.TimeZone
{
	[Intercept(InterceptorService.Security)]
	public interface ITimeZoneBL
	{
		DateTime ConvertTime(DateTime dateTime, TimeZoneEntity sourceTimeZone, TimeZoneEntity destinationTimeZone);

		Task<IEnumerable<TimeZoneEntity>> GetTimeZoneInfoByUser(int idUser);
	}
}
