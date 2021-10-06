using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Listings.Expense;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	[TestFixture]
	public class ListingExpensesBLTest
	{

		[Test]
		public async Task Test_GetListingExpensesAsync()
		{
			var listingExpensesDAL = new Mock<IListingExpenseDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingExpensesDAL.Setup(dal => dal.GetListingExpensesAsync(It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<ListingExpenseInfo>>(new List<ListingExpenseInfo>()));
			
			//Act
			var listingExpensesBL = new ListingExpenseBL(listingExpensesDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingExpensesBL.GetListingExpensesAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddListingExpenseAsync()
		{
			var listingExpensesDAL = new Mock<IListingExpenseDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingExpensesDAL.Setup(dal => dal.AddListingExpenseAsync(It.IsAny<string>(), It.IsAny<DateTime?>(),
					It.IsAny<string>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ListingExpenseInfo()));
			
			//Act
			var listingExpensesBL = new ListingExpenseBL(listingExpensesDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingExpensesBL.AddListingExpenseAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_DeleteListingExpenseAsync()
		{
			var listingExpensesDAL = new Mock<IListingExpenseDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingExpensesDAL.Setup(dal => dal.DeleteListingExpenseAsync(It.IsAny<int>())).Returns(Task.FromResult(1));
			
			//Act
			var listingExpensesBL = new ListingExpenseBL(listingExpensesDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingExpensesBL.DeleteListingExpenseAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingExpenseCategoriesByIdWebsiteAsync()
		{
			var listingExpensesDAL = new Mock<IListingExpenseDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			listingExpensesDAL.Setup(dal => dal.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<ListingExpenseCategoryInfo>()));

			var listingExpensesBL = new ListingExpenseBL(listingExpensesDAL.Object, timeZone.Object,
				applicationUserProvider.Object);

			//Act
			var result = await listingExpensesBL.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
