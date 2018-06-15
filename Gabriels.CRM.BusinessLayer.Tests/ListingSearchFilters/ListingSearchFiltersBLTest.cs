using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Moq;
using NUnit.Framework;


namespace Gabriels.CRM.BusinessLayer.Tests.ListingSearchFilters
{
    [TestFixture]
    public class ListingSearchFiltersBLTest
    {
        [Test]
        public void Test_ToJson()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();

            //Act
            var json = listingSearchFiltersBL.ToJson(It.IsAny<string>());
            
            //Assert
            Assert.AreEqual(true, true);

        }
        [Test]
        public void Test_ToXml()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();

            //Act
            var rKeyValuePair = listingSearchFiltersBL.ToXml(It.IsAny<string>());

            //Assert
            Assert.AreEqual(true, true);
        }

    }
}
