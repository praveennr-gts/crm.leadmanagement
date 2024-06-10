using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.EnvironmentVariables;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.EnvironmentVariables
{
	class EnvironmentVariablesDAL : BaseDataAccessLayer, IEnvironmentVariablesDAL
	{
		public EnvironmentVariablesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{			
		}

		public async Task<string> GetEnvironmentVariableAsync(string variableName) 
			=> await QueryFirstOrDefaultAsync<string>("dbo.usp_CRM_GetEnvironmentVariable", new { VariableName = variableName });
	}
}
