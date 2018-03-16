using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class ConfigurationBLTest
	{
		private const string TestKey = "missingtest";
		private const string MissingTestKey = "test";

		private Configuration config;

		[SetUp]
		public void Setup()
		{
			config = new Configuration
			{
				Current = new Dictionary<string, object>
				{
					{TestKey, "test"}
				}
			};
		}

		[Test]
		public void Test_GetJsonConfiguration()
		{
			//Arrange
			var configBL = new ConfigurationBL();

			//Act
			var result = configBL.GetJsonConfiguration(config);

			//Assert
			Assert.AreEqual(result, "{\"test\":\"test\"}");
		}

		[Test]
		public void Test_GetJsonConfiguration_ShouldReturnNullString_OnNull_Configuration()
		{
			//Arrange
			var configBL = new ConfigurationBL();

			//Act
			var result = configBL.GetJsonConfiguration(It.IsAny<Configuration>());

			//Assert
			Assert.AreEqual(result, "null");
		}

		[Test]
		public void Test_GetConfiguration_DefaultConfig()
		{
			//Arrange
			var defaultConfig = "{\"host\":\"\",\"isMobile\":false,\"tplBaseUrl\":\"/includes/templates/\",\"allowChildContactsPerAccount\":false,\"enableGTS\":false,\"enableDripMarketing\":false,\"enableSingleAccount\":false,\"enablePocketListing\":false,\"enableReporting\":true,\"enableDeal\":true,\"enablePropertyWebsite\":false,\"enablePropertyDomain\":false,\"allowGoogleSync\":false,\"allowAgentAccessBrokerContacts\":false,\"enableLeadDocuments\":false,\"enablePremiumBrochureProcessing\":true,\"enableContactManager\":true,\"enableLeadListingAlert\":true,\"enableXcelerateConnect\":false,\"enableExpiredListingsOnLoad\":false,\"enableLeadCalendar\":false,\"enableBHS\":false,\"enableServiceProvider\":false,\"enableListingImpression\":false,\"enableShowings\":true,\"enableLocalCurrency\":false,\"enableListingWorkflow\":false,\"enableListingExpense\":false,\"enableTemplateStudio\":false,\"enableMessageCenter\":false,\"enableNewListingsWidget\":false,\"allowAgentDeleteLead\":false,\"allowAgentAccessBrokerListings\":false,\"enableListingEnhancement\":false,\"enableListingNotes\":false,\"enableListingDocumentPrintOrder\":false,\"enableMassEmailAudit\":false,\"enableAdminV4SSO\":false,\"enableSendEmailUsingTemplateStudio\":false,\"enableRSVP\":false,\"enableProjectManager\":false,\"enableAgentContactGroup\":false,\"enableOpenHouse\":false,\"enableSendSMSToLead\":false,\"enableShowLeadDeals\":false,\"enableAssistanceOnDemandManager\":false,\"enablePropertyMarketingImageUpload\":false,\"enablePrintOrderRadiusSupport\":false,\"enableApprovalQueue\":false,\"siteSettings\":null}";
			var configBL = new ConfigurationBL();

			//Act
			var result = configBL.GetConfiguration();

			//Assert
			Assert.AreEqual(defaultConfig, configBL.GetJsonConfiguration(result));
		}

		[Test]
		public void Test_ExistsKeyInConfiguration_ShouldReturnTrue_OnPresentKey()
		{
			//Arrange
			var configBL = new ConfigurationBL();

			//Act
			var result = configBL.ExistsKeyInConfiguration(config, TestKey);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_ExistsKeyInConfiguration_ShouldReturnFalse_OnMissingKey()
		{
			//Arrange
			var configBL = new ConfigurationBL();

			//Act
			var result = configBL.ExistsKeyInConfiguration(config, MissingTestKey);

			//Assert
			Assert.IsFalse(result);
		}
	}
}
