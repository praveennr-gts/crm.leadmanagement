using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Campaign;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Campaign;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Campaign
{
	[TestFixture]
	public class CampaignBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_UpdateCampaignScheduledDateTimeAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.UpdateCampaignScheduledDateTimeAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.UpdateCampaignScheduledDateTimeAsync(It.IsAny<int>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
