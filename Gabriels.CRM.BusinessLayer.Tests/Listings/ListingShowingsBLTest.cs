using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Listings.Showings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	[TestFixture]
	public class ListingShowingsBLTest
	{
		[Test]
		public async Task Test_GetShowingsAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.GetShowingsAsync(It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<ListingShowingInfo>>(new List<ListingShowingInfo>()));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.GetShowingsAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAllShowingsAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.GetAllShowingsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<ListingShowingInfo>>(new List<ListingShowingInfo>()));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.GetAllShowingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddShowingAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.AddShowingAsync(It.IsAny<string>(), It.IsAny<DateTime?>(),
				It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>())).Returns(Task.FromResult(1));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.AddShowingAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_AppendRecordLookupAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.AppendRecordLookupAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.AppendRecordLookupAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_DeleteShowingAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.DeleteShowingAsync(It.IsAny<int>())).Returns(Task.FromResult(1));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.DeleteShowingAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateShowingAsync()
		{
			var listingShowingsDAL = new Mock<IListingShowingsDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			//Arrange
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			listingShowingsDAL.Setup(dal => dal.UpdateShowingAsync(It.IsAny<int>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

			//Act
			var listingShowingsBL = new ListingShowingsBL(listingShowingsDAL.Object, timeZone.Object,
				applicationUserProvider.Object);
			var result = await listingShowingsBL.UpdateShowingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
