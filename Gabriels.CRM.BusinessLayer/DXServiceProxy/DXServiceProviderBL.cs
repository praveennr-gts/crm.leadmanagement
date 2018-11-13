using System.IO;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;
using Gabriels.CRM.BusinessLayer.ServiceSettings;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProviderBL : BaseBL, IDXServiceProviderBL
	{
		public const string DXServiceModelConfigurationEnvironmentVariableName = "DXServiceModelConfiguration";

		private readonly IEnviromentVariablesBL _enviromentVariablesBL;

		private static RenoDxServiceClient _dxServiceClient;
		public DXServiceProviderBL(IEnviromentVariablesBL enviromentVariablesBL)
		{
			_enviromentVariablesBL = enviromentVariablesBL;
		}

		public async Task<IRenoDxService> GetDXServiceInstanceAsync()
		{
			if (_dxServiceClient == null || !_dxServiceClient.State.Equals(CommunicationState.Opened))
			{
				var dxServiceModelConfiguration = await _enviromentVariablesBL.GetEnvironmentVariableAsync(DXServiceModelConfigurationEnvironmentVariableName);
				var serviceModel = (ServiceModel) new XmlSerializer(typeof(ServiceModel)).Deserialize(new StringReader(dxServiceModelConfiguration));
				var binding = serviceModel.GetBindingFromServiceModel();
				_dxServiceClient = new RenoDxServiceClient(binding, new EndpointAddress(serviceModel.EndpointSettings.Address));
			}

			return _dxServiceClient;
		}
	}
}
