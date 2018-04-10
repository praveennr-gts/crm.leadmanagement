using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Moq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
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

		private Configuration config;

		[SetUp]
		public void Setup()
		{
			config = new Configuration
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
			var serializedConfig = JsonConvert.SerializeObject(config.Current);
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.GetJsonConfiguration(config);

			//Assert
			Assert.AreEqual(result, serializedConfig);
		}

		[Test]
		public void Test_GetJsonConfiguration_ShouldReturnNullString_OnNull_Configuration()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.GetJsonConfiguration(It.IsAny<Configuration>());

			//Assert
			Assert.AreEqual(result, "null");
		}

		[Test]
		public void Test_GetConfiguration_DefaultConfig()
		{
			//Arrange
			var serializedDefaultConfig = JsonConvert.SerializeObject(Configuration.DefaultConfiguration);
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.GetConfiguration();

			//Assert
			Assert.AreEqual(serializedDefaultConfig, timezoneBL.GetJsonConfiguration(result));
		}

		[Test]
		public void Test_GetConfiguration()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();
			var serializedConfig = JsonConvert.SerializeObject(config.Current);
			var configJObject = JObject.Parse(serializedConfig);

			var mergedonfigurationJson = JObject.FromObject(Configuration.DefaultConfiguration);
			mergedonfigurationJson.Merge(configJObject, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			//Act
			var result = timezoneBL.GetConfiguration(serializedConfig);

			//Assert
			Assert.AreEqual(JsonConvert.SerializeObject(result.Current), JsonConvert.SerializeObject(mergedonfigurationJson.ToObject<Dictionary<string, object>>()));
		}

		[Test]
		public void Test_GetConfiguration_When_IdAccountInfoIsPresent()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();
			var serializedConfig = JsonConvert.SerializeObject(config.Current);
			var configJObject = JObject.Parse(serializedConfig);

			var mergedonfigurationJson = JObject.FromObject(Configuration.DefaultConfiguration);
			mergedonfigurationJson.Merge(configJObject, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			//Act
			var result = timezoneBL.GetConfiguration(serializedConfig, JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), JToken.FromObject(It.IsAny<int>()), It.IsAny<int>(), It.IsAny<int>());
			
			//Assert
			Assert.True(timezoneBL.ExistsKeyInConfiguration(result, LeadType) 
				&& timezoneBL.ExistsKeyInConfiguration(result, LeadFlag) 
				&& timezoneBL.ExistsKeyInConfiguration(result, LeadStatus) 
				&& timezoneBL.ExistsKeyInConfiguration(result, Templates));
		}

		[Test]
		public void Test_ExistsKeyInConfiguration_ShouldReturnTrue_OnPresentKey()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.ExistsKeyInConfiguration(config, EnabledConfigurationKey);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnTrue_OnEnabledConfiguration()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.IsConfigurationFeatureEnabled(config, EnabledConfigurationKey);

			//Assert
			Assert.True(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnFalse_OnDisabledConfiguration()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.IsConfigurationFeatureEnabled(config, DisabledConfigurationKey);

			//Assert
			Assert.False(result);
		}

		[Test]
		public void Test_IsConfigurationFeatureEnabled_ShouldReturnFalse_OnMissingConfigurationKey()
		{
			//Arrange
			var timezoneBL = new ConfigurationBL();

			//Act
			var result = timezoneBL.IsConfigurationFeatureEnabled(config, Guid.NewGuid().ToString());

			//Assert
			Assert.False(result);
		}
	}
}
