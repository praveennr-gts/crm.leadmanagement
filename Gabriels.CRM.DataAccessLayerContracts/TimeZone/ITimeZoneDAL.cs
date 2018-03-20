using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Base;

namespace Gabriels.CRM.DataAccessLayerContracts.TimeZone
{
	public interface ITimeZoneDAL : IDataAccessLayer<TimeZoneInfo, int>
	{
		Task<IEnumerable<TimeZoneInfo>> GetTimeZoneInfoByUser(int idUser);
	}
}
