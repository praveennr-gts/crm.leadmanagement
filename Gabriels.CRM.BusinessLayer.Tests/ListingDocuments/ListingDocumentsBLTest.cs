using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.ListingDocuments;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ListingDocuments;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingDocuments
{
	[TestFixture]
	public class ListingDocumentsBLTest
	{
		[Test]
		public async Task Test_DeleteMkAutomationListingDocumentsAsync()
		{
			//Arrange
			var listingDocumentsDAL = new Mock<IListingDocumentsDAL>();

			listingDocumentsDAL.Setup(dal => dal.DeleteMkAutomationListingDocumentsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			var listingDocumentsBL = new ListingDocumentsBL(listingDocumentsDAL.Object);

			//Act
			var result = await listingDocumentsBL.DeleteMkAutomationListingDocumentsAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingDocumentsAsync()
		{
			//Arrange
			var listingDocumentsDAL = new Mock<IListingDocumentsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			listingDocumentsDAL.Setup(dal => dal.GetListingDocumentsAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<IEnumerable<ListingDocumentInfo>>(new List<ListingDocumentInfo>()));

			var listingDocumentsBL = new ListingDocumentsBL(listingDocumentsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await listingDocumentsBL.GetListingDocumentsAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}
