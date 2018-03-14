using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	public abstract class BaseDataAccessLayer
	{
		protected async Task<T> Query<T>(Func<IDbConnection, Task<T>> dataProvider)
		{
			try
			{
				using (var connection = new SqlConnection(Configuration.CRMConnectionString))
				{
					await connection.OpenAsync();

					return await dataProvider(connection);
				}
			}
			catch (TimeoutException)
			{
				throw;
			}
			catch (SqlException)
			{
				throw;
			}
		}
	}
}
