using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.TimeZone;
using TimeZoneInfo = Gabriels.CRM.DataAccessLayer.Entities.TimeZone.TimeZoneInfo;

namespace Gabriels.CRM.DataAccessLayer.Implementation.TimeZone
{
	public class TimeZoneDAL : BaseDataAccessLayer, ITimeZoneDAL
	{
		public int Create(TimeZoneInfo entity)
		{
			throw new NotImplementedException();
		}

		public TimeZoneInfo GetById(int id)
		{
			throw new NotImplementedException();
		}

		public void Update(TimeZoneInfo entity)
		{
			throw new NotImplementedException();
		}

		public void Delete(TimeZoneInfo entity)
		{
			throw new NotImplementedException();
		}

		public async Task<IEnumerable<TimeZoneInfo>> GetTimeZoneInfoByUser(int idUser)
		{
			return await Query(async connection =>
			{
				return await connection.QueryAsync<TimeZoneInfo>("sp_GetTimeZoneInfoByUser", new { id = idUser }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

			});
		}

	}
}
