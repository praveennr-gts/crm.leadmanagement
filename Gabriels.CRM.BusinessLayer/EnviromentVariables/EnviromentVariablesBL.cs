using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.EnviromentVariables;

namespace Gabriels.CRM.BusinessLayer.EnviromentVariables
{
	public class EnviromentVariablesBL : BaseBL, IEnviromentVariablesBL
	{
		private readonly IEnviromentVariablesDAL _enviromentVariablesDAL;
		public EnviromentVariablesBL(IEnviromentVariablesDAL enviromentVariablesDAL)
		{
			_enviromentVariablesDAL = enviromentVariablesDAL;
		}

		public async Task<String> GetEnvironmentVariableAsync(String variableName)
		{
			return await _enviromentVariablesDAL.GetEnvironmentVariableAsync(variableName);
		}
	}
}
