using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DataMiddleware;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.DXServiceProxy
{
	[TestFixture]
	public class DXServiceProxyBLTest
	{
		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldReturnEmptyListWhenConnectionInfoIsNull()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website{ IdWebsite = 0 } });
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync((ConnectionDetails)null);

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}

		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldReturnEmptyListWhenSuccessIsFalse()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Success = false
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}		

		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldReturnSuggestForRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Success = true,
					Result = new[] { new RenoRegionWithCount { Region = new RenoRegion{Id = 200}, Count = 1 } }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.ToList().Count, 1);
			Assert.AreEqual(result.First().IdRegion, 200);
		}

		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldFormatNeighborhoodRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website {IdWebsite = 0}});
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Success = true,
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) EndecaRegionLevels.Neighborhood,
								Name = "NeighborhoodName",
								City = "CityName",
								StateAbbreviation = "StateAbbreviationName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull,
				"NeighborhoodName, CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldFormatCityRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website {IdWebsite = 0}});
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Success = true,
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) EndecaRegionLevels.City,
								Name = "CityName",
								StateAbbreviation = "StateAbbreviationName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object,  connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetLocationSuggestResult_ShouldFormatStateRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var connectionProvider = new Mock<IConnectionProviderBL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser {Website = new Website {IdWebsite = 0}});
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Success = true,
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) EndecaRegionLevels.State,
								Name = "StateName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstance())
				.ReturnsAsync(renoDXService.Object);
			connectionProvider.Setup(proxy => proxy.GetConnectionInfo(It.IsAny<int>(), It.IsAny<PipelineType>()))
				.ReturnsAsync(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, connectionProvider.Object);

			//Act
			var result = await dxServiceProxyBL.GetLocationSuggestResult(It.IsAny<String>(), It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "StateName, CountryAbbreviationName");
		}
	}
}
