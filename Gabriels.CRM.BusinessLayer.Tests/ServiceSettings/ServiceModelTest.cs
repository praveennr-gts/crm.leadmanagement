using System;
using System.IO;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.ServiceSettings;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ServiceSettings
{
	[TestFixture]
	public class ServiceModelTest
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
		public void Test_GetRenoDxServiceClientAsync()
		{
			//Arrange
			var serviceModel = (ServiceModel)new XmlSerializer(typeof(ServiceModel)).Deserialize(new StringReader(dxServiceModelConfigurationXml));

			//Act
			var binding = serviceModel.GetBindingFromServiceModel();
			var address = serviceModel.EndpointSettings.Address;

			//Assert
			Assert.AreEqual(address, "net.tcp://client.dx-production.gabriels.net/reno/v7.2.0/DXService.svc");
			Assert.AreEqual(binding.Name, "NetTcpEndpoint");
		}
	}
}
