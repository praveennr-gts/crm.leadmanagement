using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingSearch
{
	[TestFixture]
	public class ListingSearchBLTests
	{
		[Test]
		public void Test_UpdateListingSearchFiltersAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.UpdateListingSearchFiltersAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingSearchBL = new ListingSearchBL(applicationUserProvider.Object, listingSearchDAL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await listingSearchBL.UpdateListingSearchFiltersAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public void Test_UpdateListingSearchStatusAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.UpdateListingSearchStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingSearchBL = new ListingSearchBL(applicationUserProvider.Object, listingSearchDAL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await listingSearchBL.UpdateListingSearchStatusAsync(It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public void Test_ResetListingSearchAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.ResetListingSearchAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingSearchBL = new ListingSearchBL(applicationUserProvider.Object, listingSearchDAL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await listingSearchBL.ResetListingSearchAsync(It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_UpdateListingSearchCampaignAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.UpdateListingSearchCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			var listingSearchBL = new ListingSearchBL(appUserProvider.Object, listingSearchDAL.Object);

			//Act
			var result = await listingSearchBL.UpdateListingSearchCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_DeleteListingSearchCampaignAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.DeleteListingSearchCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			var listingSearchBL = new ListingSearchBL(appUserProvider.Object, listingSearchDAL.Object);

			//Act
			var result = await listingSearchBL.DeleteListingSearchCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_AddLeadCampaignAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();


			listingSearchDAL.Setup(dal => dal.AddLeadCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(1));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			var listingSearchBL = new ListingSearchBL(appUserProvider.Object, listingSearchDAL.Object);

			//Act
			var result = await listingSearchBL.AddLeadCampaignAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
