using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.ConfigurationProviders.Endeca;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.DataMiddleware;
using Gabriels.CRM.DataAccessLayerContracts.DataMiddleware;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.DataMiddleware.Endeca
{
	[TestFixture]
	public class ConnectionProviderBLTest
	{				
		[Test]
		public async Task Test_GetConnectionInfo_ReturnsRequestedPipelineType()
		{
			//Arrange
			var websiteConfigurationProvider = new Mock<IWebsiteConfigurationProvider>();

			var connectionProviderDAL = new Mock<IConnectionProviderDAL>();

			connectionProviderDAL.Setup(proxy => proxy.GetAllConnectionDetailsAsync())
				.ReturnsAsync(new List<ConnectionDetailsInfo>
				{
					new ConnectionDetailsInfo{PipelineType = PipelineType.ActiveListings}, 
					new ConnectionDetailsInfo{PipelineType = PipelineType.ExpiredListings}
				});
			var connectionProviderBL = new EndecaConfigurationProvider(connectionProviderDAL.Object, websiteConfigurationProvider.Object);

			//Act
			var result = await connectionProviderBL.GetConnectionInfoAsync(It.IsAny<int>(), PipelineType.ActiveListings);

			//Assert
			Assert.AreEqual(result.PipelineType, PipelineType.ActiveListings);
		}

		[Test]
		public async Task Test_GetConnectionInfo_ReturnsNullWhenRequestedPipelineTypeNotFound()
		{
			//Arrange
			var websiteConfigurationProvider = new Mock<IWebsiteConfigurationProvider>();

			var connectionProviderDAL = new Mock<IConnectionProviderDAL>();

			connectionProviderDAL.Setup(proxy => proxy.GetAllConnectionDetailsAsync())
				.ReturnsAsync(new List<ConnectionDetailsInfo>
				{
					new ConnectionDetailsInfo{PipelineType = PipelineType.ActiveListings}, 
					new ConnectionDetailsInfo{PipelineType = PipelineType.ExpiredListings}
				});
			var connectionProviderBL = new EndecaConfigurationProvider(connectionProviderDAL.Object, websiteConfigurationProvider.Object);

			//Act
			var result = await connectionProviderBL.GetConnectionInfoAsync(It.IsAny<int>(), PipelineType.OfflineListings);

			//Assert
			Assert.IsNull(result);
		}	
	}
}
