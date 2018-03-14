using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.TimeZone;

namespace Gabriels.CRM.BusinessLayer.TimeZone
{
	public interface ITimeZoneBL
	{
		DateTime ConvertTime(DateTime dateTime, TimeZoneEntity sourceTimeZone, TimeZoneEntity destinationTimeZone);

		Task<IEnumerable<TimeZoneEntity>> GetTimeZoneInfoByUser(int idUser);
	}
}
