using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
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

			listingDAL.Setup(dal => dal.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			var listingsBL = new ListingsBL(listingDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await listingsBL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>());
			
			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

        [Test]
        public void Test_GetListingsSummaryAsync()
        {
            //Arrange
            var listingDAL = new Mock<IListingsDAL>();

            listingDAL.Setup(dal => dal.GetListingsSummaryAsync(It.IsAny<string>())).Returns(Task.FromResult(new ListingsInfo()));
            var listingsBL = new ListingsBL(listingDAL.Object);

            //Act
            AsyncTestDelegate testDelegate = async () => await listingsBL.GetListingsSummaryAsync(It.IsAny<string>());

            //Assert
            Assert.DoesNotThrowAsync(testDelegate);
        }
    }
}
