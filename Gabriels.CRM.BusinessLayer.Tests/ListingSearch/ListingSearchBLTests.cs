using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ListingSearch;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingSearch
{
	[TestFixture]
	public class ListingSearchBLTests
	{
		[Test]
		public async Task Test_UpdateListingSearchFiltersAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.UpdateListingSearchFiltersAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));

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
		public async Task Test_UpdateListingSearchStatusAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.UpdateListingSearchStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult(true));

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
		public async Task Test_ResetListingSearchAsync()
		{
			//Arrange
			var listingSearchDAL = new Mock<IListingSearchDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchDAL.Setup(dal => dal.ResetListingSearchAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult(true));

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

	}
}
