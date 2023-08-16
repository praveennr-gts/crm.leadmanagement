using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Moq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Configuration
{
	[TestFixture]
	public class ConfigurationBLTest
	{
		private const string EnabledConfigurationKey = "enabled";
		private const string DisabledConfigurationKey = "disabled";
		private const string LeadType = "leadType";
		private const string LeadFlag = "leadFlag";
		private const string ContactStatus = "contactStatus";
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
				&& configurationBL.ExistsKeyInConfiguration(ContactStatus, result)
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

			configurationDAL.Setup(dal => dal.GetPropertyTypesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<PropertyTypeInfo>>(new List<PropertyTypeInfo>()));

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

			configurationDAL.Setup(dal => dal.GetLifeStylesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<LifeStyleInfo>>(new List<LifeStyleInfo>()));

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
		public void Test_GetContactStatusesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetContactStatusesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<ContactStatusInfo>>(new List<ContactStatusInfo>()));

			//Act
			var result = configurationBL.GetContactStatusesAsync();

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

			configurationDAL.Setup(dal => dal.GetFollowUpLeadConfigurationInfoByIdAppUserContextAsync(It.IsAny<int>())).Returns(Task.FromResult<FollowUpLeadConfigurationInfo>(new FollowUpLeadConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });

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
		public async Task Test_GetWidgetsStatsConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetWidgetsStatsConfigurationByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult<WidgetConfigurationInfo>(new WidgetConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			//Act
			var result = await configurationBL.GetWidgetsStatsConfigurationAsync(It.IsAny<int>());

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
						
			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult<DashboardWidgetsConfigurationInfo>(null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			
			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync(It.IsAny<int>());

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
			
			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new DashboardWidgetsConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			
			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync(It.IsAny<int>());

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
			

			configurationDAL.Setup(dal => dal.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new DashboardWidgetsConfigurationInfo { Configuration = "test" }));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			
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
						

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object, jsSerializer.Object, authorizationManager.Object);

			//Act
			var result = await configurationBL.GetDashboardWidgetsConfigurationAsync(It.IsAny<int>());

			//Assert
			Assert.IsEmpty(result.Widgets);			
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
			var result = configurationBL.GetLeadSummaryWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetDuplicatedContactsWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetDuplicatedContactsNotificationWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetRecentInquiriesWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetSalesPipelineWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetCalendarEventsWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetNewListingsWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetMarketPulseWidgetConfigurationAsync(It.IsAny<int>());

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
			var result = configurationBL.GetNewsWidgetConfigurationAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetValidatorConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetValidatorConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<ValidatorConfigurationInfo>(new ValidatorConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetValidatorConfigurationAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetDocusignConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetDocuSignConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult<DocuSignConfigurationInfo>(new DocuSignConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetDocuSignConfigurationAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetContactTitlesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetContactTitlesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<string>>(new List<string>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetContactTitlesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetUserStatusesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var configurationBL = new ConfigurationBL(configurationDAL.Object);

			configurationDAL.Setup(dal => dal.GetUserStatusesAsync()).Returns(Task.FromResult<IEnumerable<UserStatusInfo>>(new List<UserStatusInfo>()));

			//Act
			var result = configurationBL.GetUserStatusesAsync();

			//Assert
			Assert.IsNotNull(result);
		}
		
		[Test]
		public void Test_GetBuyerTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetBuyerTypesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetBuyerTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetContactManagerColumnsConfigurationAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetContactManagerColumnsConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult(new ContactManagerColumnsConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetContactManagerColumnsConfigurationAsync();

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public void Test_GetListingEntryTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetListingEntryTypesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<ListingEntryTypeInfo>>(new List<ListingEntryTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() { IdWebsite = 1 } });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetListingEntryTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}
		
		[Test]
		public void Test_GetAlertTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetAlertTypesAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<AlertTypeInfo>>(new List<AlertTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetAlertTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}
		
		[Test]
		public void Test_GetLevelOfInterestAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetLevelOfInterestAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<LevelOfInterestInfo>>(new List<LevelOfInterestInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetLevelOfInterestAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLeadTypeByContextAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetLeadTypeByContextAsync(It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<LeadTypeInfo>>(new List<LeadTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetLeadTypeByContextAsync(It.IsAny<ApplicationUser>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetMenuLinksAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetMenuLinksAsync(It.IsAny<string>())).Returns(Task.FromResult(string.Empty));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetMenuLinksAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetCampaignEmailLimitsAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetCampaignEmailLimitsAsync(It.IsAny<int>())).Returns(Task.FromResult<CampaignEmailLimitsInfo>(new CampaignEmailLimitsInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetCampaignEmailLimitsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetRegisterUserCitiesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetRegisterUserCitiesAsync()).Returns(Task.FromResult<IEnumerable<RegistrationCityInfo>>(new List<RegistrationCityInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetRegisterUserCitiesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetPaymentTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetPaymentTypesAsync()).Returns(Task.FromResult<IEnumerable<ConfigPaymentTypeInfo>>(new List<ConfigPaymentTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetPaymentTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetActiveIdWebsitesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetActiveIdWebsitesAsync()).Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetActiveIdWebsitesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_CheckConfigurationFeatureByIdWebsiteAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.CheckConfigurationFeatureByIdWebsiteAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.CheckConfigurationFeatureByIdWebsiteAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetPhoneTypesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetPhoneTypesAsync()).Returns(Task.FromResult<IEnumerable < PhoneTypeInfo >> (new List<PhoneTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetPhoneTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

        [Test]
        public void Test_CheckPaymentAsPaidByPaymentTypeAsync()
        {
            //Arrange
            var configurationDAL = new Mock<IConfigurationDAL>();
            var applicationUserProvider = new Mock<IApplicationUserProvider>();

            configurationDAL.Setup(dal => dal.CheckPaymentAsPaidByPaymentTypeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

            var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

            //Act
            var result = configurationBL.CheckPaymentAsPaidByPaymentTypeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

		[Test]
		public void Test_GetTaskStatusesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetTaskStatusesAsync()).Returns(Task.FromResult<IEnumerable<KeyValuePair<int, string>>>(new List<KeyValuePair<int, string>>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetTaskStatusesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetTaskPrioritiesAsync()
		{
			//Arrange
			var configurationDAL = new Mock<IConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationDAL.Setup(dal => dal.GetTaskPrioritiesAsync()).Returns(Task.FromResult<IEnumerable<KeyValuePair<int, string>>>(new List<KeyValuePair<int, string>>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

			//Act
			var result = configurationBL.GetTaskPrioritiesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

        [Test]
        public void Test_CheckSubscriptionPlanAsUpgradeAsync()
        {
            //Arrange
            var configurationDAL = new Mock<IConfigurationDAL>();
            var applicationUserProvider = new Mock<IApplicationUserProvider>();

            configurationDAL.Setup(dal => dal.CheckSubscriptionPlanAsUpgradeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

            var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

            //Act
            var result = configurationBL.CheckSubscriptionPlanAsUpgradeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }

        [Test]
        public void Test_GetMonthlyPlanSubscriptionIdForCancelAsync()
        {
            //Arrange
            var configurationDAL = new Mock<IConfigurationDAL>();
            var applicationUserProvider = new Mock<IApplicationUserProvider>();

            configurationDAL.Setup(dal => dal.GetMonthlyPlanSubscriptionIdForCancelAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(string.Empty));
            applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

            var configurationBL = new ConfigurationBL(applicationUserProvider.Object, configurationDAL.Object);

            //Act
            var result = configurationBL.GetMonthlyPlanSubscriptionIdForCancelAsync(It.IsAny<int>(), It.IsAny<string>());

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
