using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.DXServiceProxy
{
	[TestFixture]
	public class DXServiceProxyBLTest
	{
		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldReturnEmptyListWhenConnectionInfoIsNull()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings)).Returns(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}

		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldReturnEmptyListWhenSuccessIsFalse()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Diagnostics = new DiagnosticsData { Success = false }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });
			configurationDAL.Setup(dal => dal.GetCustomSiteVariablesAsync(0)).Returns(Task.FromResult(new GetCustomSiteVariablesInfo()));

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}

		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldReturnSuggestForRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[] { new RenoRegionWithCount { Region = new RenoRegion { Id = 200 }, Count = 1 } }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });
			configurationDAL.Setup(dal => dal.GetCustomSiteVariablesAsync(0)).Returns(Task.FromResult(new GetCustomSiteVariablesInfo()));

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.ToList().Count, 1);
			Assert.AreEqual(result.First().IdRegion, 200);
		}

		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldFormatNeighborhoodRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) RegionLevels.Neighborhood,
								Name = "NeighborhoodName",
								City = "CityName",
								StateAbbreviation = "StateAbbreviationName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });
			configurationDAL.Setup(dal => dal.GetCustomSiteVariablesAsync(0)).Returns(Task.FromResult(new GetCustomSiteVariablesInfo()));

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull,
				"NeighborhoodName, CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldFormatCityRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) RegionLevels.City,
								Name = "CityName",
								StateAbbreviation = "StateAbbreviationName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });
			configurationDAL.Setup(dal => dal.GetCustomSiteVariablesAsync(0)).Returns(Task.FromResult(new GetCustomSiteVariablesInfo()));

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByNameWithCountAsync_ShouldFormatStateRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameWithCountAsync(It.IsAny<RegionsByNameWithCountRequest>()))
				.ReturnsAsync(new RegionsByNameWithCountResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegionWithCount
						{
							Region = new RenoRegion
							{
								SRLevel = (double) RegionLevels.State,
								Name = "StateName",
								CountryAbbreviation = "CountryAbbreviationName"
							}
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });
			configurationDAL.Setup(dal => dal.GetCustomSiteVariablesAsync(0)).Returns(Task.FromResult(new GetCustomSiteVariablesInfo()));

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameWithCountAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "StateName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByNameAsync_ShouldReturnEmptyListWhenSuccessIsFalse()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameAsync(It.IsAny<RegionsByNameRequest>()))
				.ReturnsAsync(new RegionsByNameResponse
				{
					Diagnostics = new DiagnosticsData { Success = false }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}

		[Test]
		public async Task Test_GetRegionsByNameAsync_ShouldReturnSuggestForRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameAsync(It.IsAny<RegionsByNameRequest>()))
				.ReturnsAsync(new RegionsByNameResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[] { new RenoRegion { Id = 200 } }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.ToList().Count, 1);
			Assert.AreEqual(result.First().IdRegion, 200);
		}

		[Test]
		public async Task Test_GetRegionsByNameAsync_ShouldFormatNeighborhoodRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameAsync(It.IsAny<RegionsByNameRequest>()))
				.ReturnsAsync(new RegionsByNameResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegion
						{
							SRLevel = (double) RegionLevels.Neighborhood,
							Name = "NeighborhoodName",
							City = "CityName",
							StateAbbreviation = "StateAbbreviationName",
							CountryAbbreviation = "CountryAbbreviationName"
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull,
				"NeighborhoodName, CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByNameAsync_ShouldFormatCityRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameAsync(It.IsAny<RegionsByNameRequest>()))
				.ReturnsAsync(new RegionsByNameResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegion
						{
							SRLevel = (double) RegionLevels.City,
							Name = "CityName",
							StateAbbreviation = "StateAbbreviationName",
							CountryAbbreviation = "CountryAbbreviationName"
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "CityName, StateAbbreviationName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByNameAsync_ShouldFormatStateRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByNameAsync(It.IsAny<RegionsByNameRequest>()))
				.ReturnsAsync(new RegionsByNameResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegion
						{
							SRLevel = (double) RegionLevels.State,
							Name = "StateName",
							CountryAbbreviation = "CountryAbbreviationName"
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByNameAsync(It.IsAny<String>(), new List<int>(0));

			//Assert
			Assert.AreEqual(result.First().SuggestFull, "StateName, CountryAbbreviationName");
		}

		[Test]
		public async Task Test_GetRegionsByRegionIdsAsync_ShouldReturnEmptyListWhenRegionInfoIsNull()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByRegionIdsAsync(It.IsAny<List<decimal>>());

			//Assert
			Assert.AreEqual(result, new List<RenoRegion>());
		}

		[Test]
		public async Task Test_GetRegionsByRegionIdsAsync_ShouldReturnEmptyListWhenRegionInfoIsEmpty()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal>());

			//Assert
			Assert.AreEqual(result, new List<RenoRegion>());
		}

		[Test]
		public async Task Test_GetRegionsByRegionIdsAsync_ShouldReturnEmptyListWhenConnectionInfoIsNull()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails());

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByRegionIdsAsync(It.IsAny<List<decimal>>());

			//Assert
			Assert.AreEqual(result, new List<RenoRegion>());
		}

		[Test]
		public async Task Test_GetRegionsByRegionIdsAsync_ShouldReturnEmptyListWhenSuccessIsFalse()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByRegionIdsAsync(It.IsAny<RegionsByRegionIdsRequest>()))
				.ReturnsAsync(new RegionsByRegionIdsResponse()
				{
					Diagnostics = new DiagnosticsData { Success = false },
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal>() { 1 });

			//Assert
			Assert.AreEqual(result, new List<RenoRegion>());
		}

		[Test]
		public async Task Test_GetRegionsByRegionIdsAsync_ShouldReturnSuggestForRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetRegionsByRegionIdsAsync(It.IsAny<RegionsByRegionIdsRequest>()))
				.ReturnsAsync(new RegionsByRegionIdsResponse()
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[] { new RenoRegion() }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByRegionIdsAsync(new List<decimal>() { 1 });

			//Assert
			Assert.IsTrue(result.ToList().Count > 0);
		}

		[Test]
		public async Task Test_GetRegionsByZipAsync_ShouldReturnEmptyListWhenSuccessIsFalse()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetZipsByNamesAsync(It.IsAny<ZipsByNamesRequest>()))
				.ReturnsAsync(new ZipsByNamesResponse
				{
					Diagnostics = new DiagnosticsData { Success = false }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByZipAsync(It.IsAny<string>());

			//Assert
			Assert.AreEqual(result, new List<LocationSuggestResult>());
		}

		[Test]
		public async Task Test_GetRegionsByZipAsync_ShouldReturnSuggestForRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetZipsByNamesAsync(It.IsAny<ZipsByNamesRequest>()))
				.ReturnsAsync(new ZipsByNamesResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[] { new RenoRegion { Id = 200 } }
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByZipAsync(It.IsAny<string>());

			//Assert
			Assert.AreEqual(result.ToList().Count, 1);
			Assert.AreEqual(result.First().IdRegion, 200);
		}

		[Test]
		public async Task Test_GetRegionsByZipAsync_ShouldFormatZipRegion()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var dxServiceClientProvider = new Mock<IDXServiceProviderBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var configurationDAL = new Mock<IConfigurationDAL>();
			var renoDXService = new Mock<IRenoDxService>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website { IdWebsite = 0 } });
			renoDXService.Setup(dxService => dxService.GetZipsByNamesAsync(It.IsAny<ZipsByNamesRequest>()))
				.ReturnsAsync(new ZipsByNamesResponse
				{
					Diagnostics = new DiagnosticsData { Success = true },
					Result = new[]
					{
						new RenoRegion
						{
							SRLevel = (double) RegionLevels.Zip,
							Name = "Zip",
							City = "CityName",
							StateAbbreviation = "StateAbbreviationName",
							CountryAbbreviation = "CountryAbbreviationName"
						}
					}
				});
			dxServiceClientProvider.Setup(proxy => proxy.GetDXServiceInstanceAsync())
				.ReturnsAsync(renoDXService.Object);
			elasticSearchConfigurationProvider
				.Setup(provider => provider.GetConnectionDetails(ElasticSearchType.Listings))
				.Returns(new ConnectionDetails { Host = "172.20.1.63", Index = "listings", ElasticSearchPort = 9200 });

			var dxServiceProxyBL = new DXServiceProxyBL(applicationUserProvider.Object, dxServiceClientProvider.Object, elasticSearchConfigurationProvider.Object, configurationDAL.Object);

			//Act
			var result = await dxServiceProxyBL.GetRegionsByZipAsync(It.IsAny<string>());

			//Assert
			Assert.AreEqual(result.First().SuggestFull,
				"Zip, CityName, StateAbbreviationName, CountryAbbreviationName");
		}
	}
}