using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Moq;
using NUnit.Framework;


namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	[TestFixture]
	public class ListingsBLTest
	{
		[Test]
		public void Test_DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await listingsBL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetListingsSummaryAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.GetListingsSummaryAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new AccountSummaryInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.GetAccountSummaryAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Exists_Return_Not_Null()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new MarketPulseDataInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });


			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Is_Missing_Return_Null()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<MarketPulseDataInfo>(null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });


			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}
		
		[Test]
		public async Task Test_CreatePocketListingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.CreatePocketListingAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.CreatePocketListingAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdatePocketListingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.UpdatePocketListingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.UpdatePocketListingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingExpenseCategoriesByIdWebsiteAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingDAL.Setup(dal => dal.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<ListingExpenseCategoryInfo>()));

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingsBL.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
