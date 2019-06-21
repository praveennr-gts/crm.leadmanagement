using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Moq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Tests.Configuration
{
	[TestFixture]
	public class ConfigurationBLTest
	{
		private const string EnabledConfigurationKey = "enabled";
		private const string DisabledConfigurationKey = "disabled";
		private const string LeadType = "leadType";
		private const string LeadFlag = "leadFlag";
		private const string LeadStatus = "leadStatus";
		private const string Templates = "templates";
		private const string Views = "views";

		private Entities.Configuration.Configuration _config;

		[SetUp]
		public void Setup()
		{
			_config = new Entities.Configuration.Configuration
			{
				Current = new Dictionary<string, object>
				{
					{EnabledConfigurationKey, bool.TrueString},
					{DisabledConfigurationKey, bool.FalseString}
				}
			};
		}

		[Test]
		public void Test_GetJsonConfiguration()
		{
			//Arrange
			var serializedConfig = JsonConvert.SerializeObject(_config.Current);
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.GetJsonConfiguration(_config);

			//Assert
			Assert.AreEqual(result, serializedConfig);
		}

		[Test]
		public void Test_GetJsonConfiguration_ShouldReturnNullString_OnNull_Configuration()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.GetJsonConfiguration(It.IsAny<Entities.Configuration.Configuration>());

			//Assert
			Assert.AreEqual(result, "null");
		}

		[Test]
		public void Test_GetConfiguration_DefaultConfig()
		{
			//Arrange
			var serializedDefaultConfig = JsonConvert.SerializeObject(Entities.Configuration.Configuration.DefaultConfiguration);
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.GetConfiguration();

			//Assert
			Assert.AreEqual(serializedDefaultConfig, configurationBL.GetJsonConfiguration(result));
		}

		[Test]
		public void Test_GetConfiguration()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());
			var serializedConfig = JsonConvert.SerializeObject(_config.Current);
			var configJObject = JObject.Parse(serializedConfig);

			var mergedonfigurationJson = JObject.FromObject(Entities.Configuration.Configuration.DefaultConfiguration);
			mergedonfigurationJson.Merge(configJObject, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			//Act
			var result = configurationBL.GetConfiguration(serializedConfig);

			//Assert
			Assert.AreEqual(JsonConvert.SerializeObject(result.Current), JsonConvert.SerializeObject(mergedonfigurationJson.ToObject<Dictionary<string, object>>()));
		}

		[Test]
		public void Test_GetConfiguration_When_IdAccountInfoIsPresent()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());
			var serializedConfig = JsonConvert.SerializeObject(_config.Current);
			var configJObject = JObject.Parse(serializedConfig);

			var mergedonfigurationJson = JObject.FromObject(Entities.Configuration.Configuration.DefaultConfiguration);
			mergedonfigurationJson.Merge(configJObject, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			//Act
			var result = configurationBL.GetConfiguration(serializedConfig, JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.True(configurationBL.ExistsKeyInConfiguration(LeadType, result)
				&& configurationBL.ExistsKeyInConfiguration(LeadFlag, result)
				&& configurationBL.ExistsKeyInConfiguration(LeadStatus, result)
				&& configurationBL.ExistsKeyInConfiguration(Templates, result)
				&& configurationBL.ExistsKeyInConfiguration(Views, result));
		}

		[Test]
		public void Test_ExistsKeyInConfiguration_ShouldReturnTrue_OnPresentKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.ExistsKeyInConfiguration(EnabledConfigurationKey, _config);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnTrue_OnEnabledConfiguration()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.IsConfigurationFeatureEnabled(EnabledConfigurationKey, _config);

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnFalse_OnDisabledConfiguration()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.IsConfigurationFeatureEnabled(DisabledConfigurationKey, _config);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnFalse_OnMissingConfigurationKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.IsConfigurationFeatureEnabled(Guid.NewGuid().ToString(), _config);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_AllowAgentAccessBrokerContacts_ShouldReturnFalse_OnMissingConfigurationKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.AllowAgentAccessBrokerContacts(new Entities.Configuration.Configuration { Current = new Dictionary<string, object>() });

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_AllowAgentAccessBrokerContacts_ShouldReturnTrue_OnEnabledConfigurationKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.AllowAgentAccessBrokerContacts(new Entities.Configuration.Configuration
			{
				Current = new Dictionary<string, object>
				{
					{FeatureFlags.AllowAgentAccessBrokerContacts, true}
				}
			});

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_AllowBrokerAccessAgentContacts_ShouldReturnTrue_OnMissingConfigurationKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.AllowBrokerAccessAgentContacts(new Entities.Configuration.Configuration { Current = new Dictionary<string, object>() });

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_AllowBrokerAccessAgentContacts_ShouldReturnTrue_OnEnabledConfigurationKey()
		{
			//Arrange
			var configurationBL = new ConfigurationBL(It.IsAny<IConfigurationDAL>());

			//Act
			var result = configurationBL.AllowBrokerAccessAgentContacts(new Entities.Configuration.Configuration
			{
				Current = new Dictionary<string, object>
				{
					{FeatureFlags.AllowBrokerAccessAgentContacts, true}
				}
			});

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_GetPropertyTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetPropertyTypesAsync()).Returns(Task.FromResult<IEnumerable<PropertyTypeInfo>>(new List<PropertyTypeInfo>()));

			//Act
			var result = configurationBL.GetPropertyTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLifeStylesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetLifeStylesAsync()).Returns(Task.FromResult<IEnumerable<LifeStyleInfo>>(new List<LifeStyleInfo>()));

			//Act
			var result = configurationBL.GetLifeStylesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetChannelsAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetChannelsAsync()).Returns(Task.FromResult<IEnumerable<ChannelInfo>>(new List<ChannelInfo>()));

			//Act
			var result = configurationBL.GetChannelsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetClientCustomerTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetClientCustomerTypesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<ClientCustomerTypeInfo>>(new List<ClientCustomerTypeInfo>()));

			//Act
			var result = configurationBL.GetClientCustomerTypesAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetPurchaseTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetPurchaseTypesAsync()).Returns(Task.FromResult<IEnumerable<ContactPurchaseTypeInfo>>(new List<ContactPurchaseTypeInfo>()));

			//Act
			var result = configurationBL.GetPurchaseTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLeadStatusesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetLeadStatusesAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<LeadStatusInfo>>(new List<LeadStatusInfo>()));

			//Act
			var result = configurationBL.GetLeadStatusesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLeadTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetLeadTypesAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<LeadTypeInfo>>(new List<LeadTypeInfo>()));

			//Act
			var result = configurationBL.GetLeadTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetPropertyDescriptionTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetPropertyDescriptionTypesAsync()).Returns(Task.FromResult<IEnumerable<PropertyDescriptionTypeInfo>>(new List<PropertyDescriptionTypeInfo>()));

			//Act
			var result = configurationBL.GetPropertyDescriptionTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetContactSecondaryOwnerConfigurationInfoAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<ContactSecondaryOwnerConfigurationInfo>>(new List<ContactSecondaryOwnerConfigurationInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetContactSecondaryOwnerConfigurationInfoAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetFollowUpLeadConfigurationInfoAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetFollowUpLeadConfigurationInfoByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult<FollowUpLeadConfigurationInfo>(new FollowUpLeadConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetFollowUpLeadConfigurationInfoAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetPropertyPurposesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetPropertyPurposesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<PropertyPurposeInfo>>(new List<PropertyPurposeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			//Act
			var result = configurationBL.GetPropertyDescriptionTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetWidgetsStatsConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetWidgetsStatsConfigurationByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetWidgetsStatsConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		
		[Test]
		public async Task Test_GetDashboardWidgetsConfigurationAsync_WhenNoRecord_Returns_Null()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult<DashboardWidgetsConfigurationInfo>(null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(null);

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, dynamicDataProviderFactory.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync();

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetDashboardWidgetsConfigurationAsync_WhenEmptyOrNullConfiguration_Returns_Null()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new DashboardWidgetsConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(null);

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, dynamicDataProviderFactory.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync();

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetDashboardWidgetsConfigurationAsync_Widgets_Should_Be_Removed_When_Permission_Missing()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new DashboardWidgetsConfigurationInfo { Json = "test" }));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			authorizationManager.Setup(manager => manager.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), It.IsAny<int>())).Returns(false);
			jsSerializer.Setup(serializer => serializer.Deserialize<Entities.Configuration.DashboardWidgetsConfiguration>(It.IsAny<string>()))
				.Returns(new Entities.Configuration.DashboardWidgetsConfiguration
				{
					Widgets = new[]
					{
						new Entities.Configuration.DashboardWidgetConfig
						{
							Permissions = new string[]{ "somepermissions" }
						}
						

					}
					

				});
			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(null);			

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, dynamicDataProviderFactory.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync();

			//Assert
			Assert.IsEmpty(result.Widgets);			
		}

		[Test]
		public async Task Test_GetDashboardWidgetsConfigurationAsync_Return_Cached_Version()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(new DashboardWidgetsConfiguration());

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, dynamicDataProviderFactory.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLeadSummaryConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetLeadSummaryWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetLeadSummaryWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetDuplicatedContactsWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetDuplicatedContactsWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetDuplicatedContactsWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetDuplicatedContactsNotificationWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetDuplicatedContactsNotificationWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetDuplicatedContactsNotificationWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetRecentInquiriesWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetRecentInquiriesWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetRecentInquiriesWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetSalesPipelineWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetSalesPipelineWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetSalesPipelineWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetCalendarEventsWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetCalendarEventsWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetCalendarEventsWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetNewListingsWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetNewListingsWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetNewListingsWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetMarketPulseWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetMarketPulseWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetMarketPulseWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetNewsWidgetConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetNewsWidgetConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = configurationBL.GetNewsWidgetConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}


	}
}
