using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.TimeZone;

namespace Gabriels.CRM.BusinessLayer.TimeZone
{
	public class TimeZoneBL : BaseBL, ITimeZoneBL
	{
		private ITimeZoneDAL timeZoneDal;

		public TimeZoneBL(ITimeZoneDAL timeZoneDal)
		{
			this.timeZoneDal = timeZoneDal;
		}

		public DateTime ConvertTime(DateTime dateTime, TimeZoneEntity sourceTimeZone, TimeZoneEntity destinationTimeZone)
		{
			throw new NotImplementedException();
		}

		public async Task<IEnumerable<TimeZoneEntity>> GetTimeZoneInfoByUser(int idUser)
		{
			var timeZoneInfos = await timeZoneDal.GetTimeZoneInfoByUser(idUser);

			return timeZoneInfos.ToList().ConvertAll(mapper.Map<TimeZoneEntity>);
		}
	}
}
