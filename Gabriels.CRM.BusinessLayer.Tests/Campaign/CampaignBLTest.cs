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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

			campaignDAL.Setup(dal => dal.GetListingSearchCampaignsByIdContactAsync(It.IsAny<int>(), It.IsAny<int>()))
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

		[Test]
		public async Task Test_GetQueueDripEmailPendingAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetQueueDripEmailPendingAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<QueueDripEmailPendingInfo>(new QueueDripEmailPendingInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetQueueDripEmailPendingAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateQueueDripEmailAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.UpdateQueueDripEmailAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.UpdateQueueDripEmailAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateDripEmailStatusAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.UpdateDripEmailStatusAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.UpdateDripEmailStatusAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateCampaignStatusAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.UpdateCampaignStatusAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.UpdateCampaignStatusAsync(It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingSearchesAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetListingSearchesAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<ListingSearchCampaignInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetListingSearchesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMassEmailCampaignAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetMassEmailCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<MassEmailCampaignInfo>, int>(new List<MassEmailCampaignInfo>(), 0)));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetMassEmailCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDripMarketingCampaignsAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetDripMarketingCampaignsAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DripMarketingCampaignInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetDripMarketingCampaignsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetListingSearchByIdAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetListingSearchByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<ListingSearchCampaignInfo>(new ListingSearchCampaignInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetListingSearchByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCampaignEmailsAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetCampaignEmailsAsync(It.IsAny<int>(), It.IsAny<int>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetCampaignEmailsAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCampaignEmailImpressionsAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetCampaignEmailImpressionsAsync(It.IsAny<int>(), It.IsAny<int>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetCampaignEmailImpressionsAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_UpdateDripMarketingCampaignAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.UpdateDripMarketingCampaignAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.UpdateDripMarketingCampaignAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_AddDripMarketingCampaignAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.AddDripMarketingCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.AddDripMarketingCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}
		[Test]
		public async Task Test_AddMassEmailCampaignAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.AddMassEmailCampaignAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.AddMassEmailCampaignAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMassEmailRecipientGroupsAsync()
		{
			//Arrange
			var campaignDAL = new Mock<ICampaignDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();

			campaignDAL.Setup(dal => dal.GetMassEmailRecipientGroupsAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<CampaignReciepientGroupsInfo>(new CampaignReciepientGroupsInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(new DateTime());

			var campaignBL = new CampaignBL(campaignDAL.Object, appUserProvider.Object, timezoneBL.Object);

			//Act
			var result = await campaignBL.GetMassEmailRecipientGroupsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
