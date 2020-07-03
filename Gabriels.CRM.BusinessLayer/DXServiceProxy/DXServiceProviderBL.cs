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
				//var dxServiceModelConfiguration = await _enviromentVariablesBL.GetEnvironmentVariableAsync(DXServiceModelConfigurationEnvironmentVariableName);
				var dxServiceModelConfiguration = "<serviceModel><name>DXService</name><binding><bindingType>NetTcpBinding</bindingType><name>NetTcpEndpoint</name><closeTimeout>1</closeTimeout><openTimeout>1</openTimeout><receiveTimeout>10</receiveTimeout><sendTimeout>1</sendTimeout><transactionFlow>false</transactionFlow><transferMode>Buffered</transferMode><transactionProtocol>OleTransactions</transactionProtocol><hostNameComparisonMode>StrongWildcard</hostNameComparisonMode><listenBacklog>10</listenBacklog><maxBufferPoolSize>524288</maxBufferPoolSize><maxBufferSize>1065536</maxBufferSize><maxConnections>10</maxConnections><maxReceivedMessageSize>1065536</maxReceivedMessageSize><readerQuotas><maxDepth>32</maxDepth><maxStringContentLength>8192</maxStringContentLength><maxArrayLength>16384</maxArrayLength><maxBytesPerRead>4096</maxBytesPerRead><maxNameTableCharCount>16384</maxNameTableCharCount></readerQuotas></binding><endpoint><name>NetTcpEndpoint</name><address>net.tcp://client.dx-production.gabriels.net/reno/v8.3.2.1/DXService.svc</address><binding>netTcpBinding</binding><bindingConfiguration>NetTcpEndpoint</bindingConfiguration><contract>DXService.IRenoDxService</contract></endpoint></serviceModel>";//await _enviromentVariablesBL.GetEnvironmentVariableAsync(DXServiceModelConfigurationEnvironmentVariableName);
				var serviceModel = (ServiceModel) new XmlSerializer(typeof(ServiceModel)).Deserialize(new StringReader(dxServiceModelConfiguration));
				var binding = serviceModel.GetBindingFromServiceModel();
				_dxServiceClient = new RenoDxServiceClient(binding, new EndpointAddress(serviceModel.EndpointSettings.Address));
			}

			return _dxServiceClient;
		}
	}
}
