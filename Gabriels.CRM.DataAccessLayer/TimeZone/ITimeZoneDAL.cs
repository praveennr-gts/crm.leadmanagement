using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.TimeZone;

namespace Gabriels.CRM.DataAccessLayer.TimeZone
{
	public interface ITimeZoneDAL : IDataAccessLayer<TimeZoneInfo, int>
	{
		Task<IEnumerable<TimeZoneInfo>> GetTimeZoneInfoByUser(int idUser);
	}
}
