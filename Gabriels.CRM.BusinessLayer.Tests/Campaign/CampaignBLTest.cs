using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Campaign;
using Gabriels.CRM.BusinessLayer.Entities.Account;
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

			campaignDAL.Setup(dal => dal.UpdateCampaignScheduledDateTimeAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object);

			//Act
			var result = await campaignBL.UpdateCampaignScheduledDateTimeAsync(It.IsAny<int>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
