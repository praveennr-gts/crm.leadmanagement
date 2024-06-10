using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.BusinessLayer.ServiceSettings;
using System.IO;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public class DXServiceProviderBL : BaseBL, IDXServiceProviderBL
	{
		public const string DXServiceModelConfigurationEnvironmentVariableName = "DXServiceModelConfiguration";

		private readonly IEnvironmentVariablesBL _environmentVariablesBL;

		private static RenoDxServiceClient _dxServiceClient;
		public DXServiceProviderBL(IEnvironmentVariablesBL environmentVariablesBL)
		{
			_environmentVariablesBL = environmentVariablesBL;
		}

		public async Task<IRenoDxService> GetDXServiceInstanceAsync()
		{
			if (_dxServiceClient == null || !_dxServiceClient.State.Equals(CommunicationState.Opened))
			{
				var dxServiceModelConfiguration = await _environmentVariablesBL.GetEnvironmentVariableAsync(DXServiceModelConfigurationEnvironmentVariableName);
				var serviceModel = (ServiceModel)new XmlSerializer(typeof(ServiceModel)).Deserialize(new StringReader(dxServiceModelConfiguration));
				var binding = serviceModel.GetBindingFromServiceModel();
				_dxServiceClient = new RenoDxServiceClient(binding, new EndpointAddress(serviceModel.EndpointSettings.Address));
			}

			return _dxServiceClient;
		}
	}
}
