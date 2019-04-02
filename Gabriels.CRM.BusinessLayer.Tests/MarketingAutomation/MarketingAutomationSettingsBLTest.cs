using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.MarketingAutomationSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayerContracts.MarketingAutomationSettings;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.MarketingAutomation
{
	[TestFixture]
	public class MarketingAutomationSettingsBLTest
	{
		[Test]
		public async Task Test_GetMkAutomationSettingsAsync()
		{
			//Arrange
			var mkAutomationSettingsDAL = new Mock<IMarketingAutomationSettingsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			mkAutomationSettingsDAL.Setup(dal => dal.GetMkAutomationSettingsAsync(It.IsAny<int>())).Returns(Task.FromResult(new Tuple<IEnumerable<TemplateInfo>, IEnumerable<MarketingAutomationSettingInfo>, IEnumerable<ContactTagInfo>>(new List<TemplateInfo>(), new List<MarketingAutomationSettingInfo> { new MarketingAutomationSettingInfo()}, new List<ContactTagInfo>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context { IdAppUserContext = 1 }
			});

			var mkAutomationSettingsBL = new MarketingAutomationSettingsBL(mkAutomationSettingsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await mkAutomationSettingsBL.GetMkAutomationSettingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SaveMkAutomationSettingsAsync()
		{
			//Arrange
			var mkAutomationSettingsDAL = new Mock<IMarketingAutomationSettingsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			mkAutomationSettingsDAL.Setup(dal => dal.SaveMkAutomationSettingsAsync(
				It.IsAny<int>(), 
				It.IsAny<IEnumerable<TypeIdValueInfo<string>>>(),
				It.IsAny<int>(), 
				It.IsAny<string>(), 
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<bool>(),
				It.IsAny<IEnumerable<IntValueInfo>>(),
				It.IsAny<bool>(),
				It.IsAny<int>(),
				It.IsAny<bool>()
				)).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context { IdAppUserContext = 1 }
			});

			var mkAutomationSettingsBL = new MarketingAutomationSettingsBL(mkAutomationSettingsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await mkAutomationSettingsBL.SaveMkAutomationSettingsAsync(
									It.IsAny<IEnumerable<TypeIdValue<string>>>(),
									It.IsAny<int>(),
									It.IsAny<string>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<bool>(),
									It.IsAny<IEnumerable<IntValue>>(),
									It.IsAny<bool>(),
									It.IsAny<int>(),
									It.IsAny<bool>()
									);

			//Assert
			Assert.IsTrue(result > 0);
		}
	}
}