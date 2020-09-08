using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingNotes;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ListingNotes;
using Gabriels.CRM.DataAccessLayerContracts.ListingNotes;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingNotes
{
	[TestFixture]
	public class ListingNotesBLTest
	{
		[Test]
		public async Task Test_DeleteListingNoteAsync()
		{
			//Arrange
			var listingNotesDAL = new Mock<IListingNotesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			listingNotesDAL.Setup(dal => dal.DeleteListingNoteAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<int>(1));

			var listingNotesBL = new ListingNotesBL(listingNotesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await listingNotesBL.DeleteListingNoteAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateListingNoteAsync()
		{
			//Arrange
			var listingNotesDAL = new Mock<IListingNotesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			listingNotesDAL.Setup(dal => dal.UpdateListingNoteAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<int>(1));

			var listingNotesBL = new ListingNotesBL(listingNotesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await listingNotesBL.UpdateListingNoteAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_AddListingNoteAsync()
		{
			//Arrange
			var listingNotesDAL = new Mock<IListingNotesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			listingNotesDAL.Setup(dal => dal.AddListingNoteAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var listingNotesBL = new ListingNotesBL(listingNotesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await listingNotesBL.AddListingNoteAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingNotesAsync()
		{
			//Arrange
			var listingNotesDAL = new Mock<IListingNotesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			listingNotesDAL.Setup(dal => dal.GetListingNotesAsync(It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<ListingNoteInfo>>(new List<ListingNoteInfo>()));

			var listingNotesBL = new ListingNotesBL(listingNotesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await listingNotesBL.GetListingNotesAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}

