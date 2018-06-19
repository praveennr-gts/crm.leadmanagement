using System.Collections.Generic;
using System.Text.RegularExpressions;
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
            var validXml =
                "<searchParameters xmlns:d1p1=\"http://schemas.datacontract.org/2004/07/Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters\" xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\">  <d1p1:IdMLS i:nil=\"true\" />  <d1p1:bathrooms>    <name>3+</name>    <value>3</value>  </d1p1:bathrooms>  <d1p1:bedrooms>    <name>3+</name>    <value>3</value>  </d1p1:bedrooms>  <d1p1:channel i:nil=\"true\" />  <d1p1:datasourcetype i:nil=\"true\" />  <d1p1:keyword i:nil=\"true\" />  <d1p1:lifeStyles i:nil=\"true\" />  <d1p1:locations i:nil=\"true\" />  <d1p1:lotacreage i:nil=\"true\" />  <d1p1:office i:nil=\"true\" />  <d1p1:openhouse i:nil=\"true\" />  <d1p1:parkings i:nil=\"true\" />  <d1p1:petPolicies i:nil=\"true\" />  <d1p1:priceMax>999000000</d1p1:priceMax>  <d1p1:priceMin>0</d1p1:priceMin>  <d1p1:propertyTypes i:nil=\"true\" />  <d1p1:searchAddress i:nil=\"true\" />  <d1p1:sizeMax>999000000</d1p1:sizeMax>  <d1p1:sizeMin>0</d1p1:sizeMin></searchParameters>";

            var validJson = "{\"baths\":\"3|3+\",\"beds\":\"3|3+\",\"pricemin\":\"0|0\",\"pricemax\":\"999000000|999000000\",\"sizemin\":\"0|0\",\"sizemax\":\"999000000|999000000\",\"keyword\":\"\"}";
            var resultJson = listingSearchFiltersBL.ToJson(validXml);
            //Assert
            Assert.AreEqual(resultJson, validJson, "Error in Test_ToJson");

        }
        [Test]
        public void Test_ToJson_WhenXmlStringIsNull_ShouldReturn_EmptyString()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            //Act
            var resultJson = listingSearchFiltersBL.ToJson(null);
            //Assert
            Assert.AreEqual(resultJson, "", "Error in Test_ToJson_WhenXmlStringIsNull_ShouldReturn_EmptyString");

        }
        [Test]
        public void Test_ToJson_WhenXmlStringIsEmpty_ShouldReturn_EmptyString()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            //Act
            var resultJson = listingSearchFiltersBL.ToJson("");
            //Assert
            Assert.AreEqual(resultJson,"", "Error in Test_ToJson_WhenXmlStringIsEmpty_ShouldReturn_EmptyString");

        }
        [Test]
        public void Test_ToXml()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            var shouldReturnXml =
                "<searchParametersxmlns:d1p1=\"http://schemas.datacontract.org/2004/07/Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters\"xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\"><d1p1:IdMLSi:nil=\"true\"/><d1p1:bathrooms><name>3+</name><value>3</value></d1p1:bathrooms><d1p1:bedrooms><name>3+</name><value>3</value></d1p1:bedrooms><d1p1:channeli:nil=\"true\"/><d1p1:datasourcetypei:nil=\"true\"/><d1p1:keywordi:nil=\"true\"/><d1p1:lifeStylesi:nil=\"true\"/><d1p1:locationsi:nil=\"true\"/><d1p1:lotacreagei:nil=\"true\"/><d1p1:officei:nil=\"true\"/><d1p1:openhousei:nil=\"true\"/><d1p1:parkingsi:nil=\"true\"/><d1p1:petPoliciesi:nil=\"true\"/><d1p1:priceMax>999000000</d1p1:priceMax><d1p1:priceMin>0</d1p1:priceMin><d1p1:propertyTypesi:nil=\"true\"/><d1p1:searchAddressi:nil=\"true\"/><d1p1:sizeMax>999000000</d1p1:sizeMax><d1p1:sizeMin>0</d1p1:sizeMin></searchParameters>";
            var json = "{\"baths\":\"3|3+\",\"beds\":\"3|3+\",\"pricemin\":\"0|0\",\"pricemax\":\"999000000|999000000\",\"sizemin\":\"0|0\",\"sizemax\":\"999000000|999000000\",\"keyword\":\"\"}";
            //Act
            var rKeyValuePair = listingSearchFiltersBL.ToXml(json);
            //Assert
            Assert.AreEqual(shouldReturnXml, Regex.Replace(rKeyValuePair.Value, @"\s",""), "Error in Test_ToXml");
        }
        [Test]
        public void Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            //Act
            var rKeyValuePair = listingSearchFiltersBL.ToXml("");
            //Assert
            Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

        }
        [Test]
        public void Test_ToXml_WhenJsonStringIsNull_ShouldReturn_EmptyString()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            //Act
            var rKeyValuePair = listingSearchFiltersBL.ToXml(null);
            //Assert
            Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

        }
        [Test]
        public void Test_ToXml_WhenJsonStringIsInvalid_ShouldReturn_EmptyString()
        {
            //Arrange
            var listingSearchFiltersBL = new ListingSearchFiltersBL();
            //Act
            var rKeyValuePair = listingSearchFiltersBL.ToXml("{invalidjson");
            //Assert
            Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

        }

    }
}
