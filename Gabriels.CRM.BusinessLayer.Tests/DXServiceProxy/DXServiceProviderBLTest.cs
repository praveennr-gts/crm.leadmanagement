using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.DXServiceProxy
{
	[TestFixture]
	public class DXServiceProviderBLTest
	{
		private String dxServiceModelConfigurationXml = @"
								<serviceModel>
									<name>DXService</name>
									<binding>
										<bindingType>NetTcpBinding</bindingType>
										<name>NetTcpEndpoint</name>
										<closeTimeout>1</closeTimeout>
										<openTimeout>1</openTimeout>
										<receiveTimeout>10</receiveTimeout>
										<sendTimeout>1</sendTimeout>
										<transactionFlow>false</transactionFlow>
										<transferMode>Buffered</transferMode>
										<transactionProtocol>OleTransactions</transactionProtocol>
										<hostNameComparisonMode>StrongWildcard</hostNameComparisonMode>
										<listenBacklog>10</listenBacklog>
										<maxBufferPoolSize>524288</maxBufferPoolSize>
										<maxBufferSize>1065536</maxBufferSize>
										<maxConnections>10</maxConnections>
										<maxReceivedMessageSize>1065536</maxReceivedMessageSize>
										<readerQuotas>
											<maxDepth>32</maxDepth>
											<maxStringContentLength>8192</maxStringContentLength>
											<maxArrayLength>16384</maxArrayLength>
											<maxBytesPerRead>4096</maxBytesPerRead>
											<maxNameTableCharCount>16384</maxNameTableCharCount>
										</readerQuotas>
									</binding>
									<endpoint>
										<name>NetTcpEndpoint</name>
										<address>net.tcp://client.dx-production.gabriels.net/reno/v7.2.0/DXService.svc</address>
										<binding>netTcpBinding</binding>
										<bindingConfiguration>NetTcpEndpoint</bindingConfiguration>
										<contract>DXService.IRenoDxService</contract>
									</endpoint>
								</serviceModel>";

		[Test]
		public async Task Test_GetDXServiceInstance()
		{
			//Arrange
			var environmentVariablesBL = new Mock<IEnvironmentVariablesBL>();

			environmentVariablesBL.Setup(proxy => proxy.GetEnvironmentVariableAsync(It.Is<string>(value => value.Equals(DXServiceProviderBL.DXServiceModelConfigurationEnvironmentVariableName))))
				.ReturnsAsync(dxServiceModelConfigurationXml);

			//Act
			var result = await new DXServiceProviderBL(environmentVariablesBL.Object).GetDXServiceInstanceAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetDXServiceInstance_ThrowsExceptionWhenConfigurationIsNull()
		{
			//Arrange
			var environmentVariablesBL = new Mock<IEnvironmentVariablesBL>();

			environmentVariablesBL.Setup(proxy => proxy.GetEnvironmentVariableAsync(It.Is<string>(value => value.Equals(DXServiceProviderBL.DXServiceModelConfigurationEnvironmentVariableName))))
				.ReturnsAsync((string)null);

			//Act
			AsyncTestDelegate testDelegate = async () => await new DXServiceProviderBL(environmentVariablesBL.Object).GetDXServiceInstanceAsync();

			//Assert
			Assert.ThrowsAsync<ArgumentNullException>(testDelegate);
		}

		[Test]
		public void Test_GetDXServiceInstance_ThrowsExceptionWhenConfigurationIsEmpty()
		{
			//Arrange
			var environmentVariablesBL = new Mock<IEnvironmentVariablesBL>();

			environmentVariablesBL.Setup(proxy => proxy.GetEnvironmentVariableAsync(It.Is<string>(value => value.Equals(DXServiceProviderBL.DXServiceModelConfigurationEnvironmentVariableName))))
				.ReturnsAsync(String.Empty);

			//Act
			AsyncTestDelegate testDelegate = async () => await new DXServiceProviderBL(environmentVariablesBL.Object).GetDXServiceInstanceAsync();

			//Assert
			Assert.ThrowsAsync<InvalidOperationException>(testDelegate);
		}
	}
}
