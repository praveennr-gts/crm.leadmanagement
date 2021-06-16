using Gabriels.CRM.BusinessLayer.Listings.MarketingRequest;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	[TestFixture]
	public class ListingMarketingRequestBLTest
	{
		[Test]
		public async Task Test_CreateListingMarketingRequestAsync()
		{
			var listingMarketingRequestDAL = new Mock<IListingMarketingRequestDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingMarketingRequestDAL.Setup(dal => dal.CreateListingMarketingRequestAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(1));

			var listingMarketingRequestBL = new ListingMarketingRequestBL(listingMarketingRequestDAL.Object,
				timeZone.Object, applicationUserProvider.Object);
			//Act
			var result = await listingMarketingRequestBL.CreateListingMarketingRequestAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingMarketingRequestAsync()
		{
			var listingMarketingRequestDAL = new Mock<IListingMarketingRequestDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingMarketingRequestDAL.Setup(dal => dal.GetListingMarketingRequestAsync(It.IsAny<string>()))
				.Returns(Task.FromResult<MarketingRequestInfo>(new MarketingRequestInfo()));

			var listingMarketingRequestBL = new ListingMarketingRequestBL(listingMarketingRequestDAL.Object,
				timeZone.Object, applicationUserProvider.Object);
			//Act
			var result = await listingMarketingRequestBL.GetListingMarketingRequestAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
		[Test]
		public async Task Test_GetListingRawDataByIdAsync()
		{
			var listingMarketingRequestDAL = new Mock<IListingMarketingRequestDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingMarketingRequestDAL.Setup(dal => dal.GetListingRawDataByIdAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new RawXmlDataInfo()));


			var listingMarketingRequestBL = new ListingMarketingRequestBL(listingMarketingRequestDAL.Object,
				timeZone.Object, applicationUserProvider.Object);
			//Act
			var result = await listingMarketingRequestBL.GetListingRawDataByIdAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
