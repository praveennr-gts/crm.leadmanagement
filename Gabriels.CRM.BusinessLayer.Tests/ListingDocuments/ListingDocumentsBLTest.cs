using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.ListingDocuments;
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

	}
}
