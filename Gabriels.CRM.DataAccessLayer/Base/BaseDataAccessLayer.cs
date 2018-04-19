using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract class BaseDataAccessLayer
	{
		protected T Query<T>(Func<IDbConnection, T> dataProvider)
		{
			try
			{
				using (var connection = new SqlConnection(Configuration.CRMConnectionString))
				{
					connection.Open();

					return dataProvider(connection);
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

		protected async Task<T> QueryAsync<T>(Func<IDbConnection, Task<T>> dataProvider)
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

        protected async Task ExecuteAsync(Func<IDbConnection, Task> dataProvider)
        {
            try
            {
                using (var connection = new SqlConnection(Configuration.CRMConnectionString))
                {
                    await connection.OpenAsync();

                    await dataProvider(connection);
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
