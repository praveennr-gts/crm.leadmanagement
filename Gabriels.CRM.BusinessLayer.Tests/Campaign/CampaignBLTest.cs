using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Campaigns;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayerContracts.Campaigns;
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

		[Test]
		public async Task Test_GetListingSearchCampaignsByIdContactAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var listingSearchFilters = new Mock<IListingSearchFilters>();

			campaignDAL.Setup(dal => dal.GetListingSearchCampaignsByIdContactAsync(It.IsAny<int>(),It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<ListingSearchCampaignInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object, listingSearchFilters.Object);

			//Act
			var result = await campaignBL.GetListingSearchCampaignsByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDripMarketingCampaignsByIdContactAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var listingSearchFilters = new Mock<IListingSearchFilters>();

			campaignDAL.Setup(dal => dal.GetDripMarketingCampaignsByIdContactAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DripMarketingCampaignInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object, listingSearchFilters.Object);

			//Act
			var result = await campaignBL.GetDripMarketingCampaignsByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDripMarketingCampaignsByIdListingAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var listingSearchFilters = new Mock<IListingSearchFilters>();

			campaignDAL.Setup(dal => dal.GetDripMarketingCampaignsByIdListingAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DripMarketingCampaignInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object, listingSearchFilters.Object);

			//Act
			var result = await campaignBL.GetDripMarketingCampaignsByIdListingAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCampaignEmailCountSentTodayByUserAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var listingSearchFilters = new Mock<IListingSearchFilters>();

			campaignDAL.Setup(dal => dal.GetCampaignEmailCountSentTodayByUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object, listingSearchFilters.Object);

			//Act
			var result = await campaignBL.GetCampaignEmailCountSentTodayByUserAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
