using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.EnviromentVariables;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.EnviromentVariables
{
	class EnviromentVariablesDAL : BaseDataAccessLayer, IEnviromentVariablesDAL
	{
		public EnviromentVariablesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{			
		}

		public async Task<String> GetEnvironmentVariableAsync(String variableName)
		{
			return await QueryFirstOrDefaultAsync<String>("dbo.usp_CRM_GetEnvironmentVariable", new { VariableName = variableName });
		}
	}
}
