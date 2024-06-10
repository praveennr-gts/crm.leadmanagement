using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.EnvironmentVariables;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EnvironmentVariables
{
	public class EnvironmentVariablesBL : BaseBL, IEnvironmentVariablesBL
	{
		private readonly IEnvironmentVariablesDAL _environmentVariablesDAL;

		public EnvironmentVariablesBL(IEnvironmentVariablesDAL environmentVariablesDAL)
		{
			_environmentVariablesDAL = environmentVariablesDAL;
		}

		public async Task<string> GetEnvironmentVariableAsync(string variableName) 
			=> await _environmentVariablesDAL.GetEnvironmentVariableAsync(variableName);
	}
}
