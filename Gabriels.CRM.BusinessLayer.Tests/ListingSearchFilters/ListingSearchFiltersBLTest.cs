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
		//[Test]
		//public void Test_ToJson()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();

		//	//Act
		//	var validXml =
		//		"<searchParameters xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\">  <IdMLS i:nil=\"true\" />  <bathrooms>    <name>3+</name>    <value>3</value>  </bathrooms>  <bedrooms>    <name>3+</name>    <value>3</value>  </bedrooms>  <channel i:nil=\"true\" />  <datasourcetype i:nil=\"true\" />  <keyword i:nil=\"true\" />  <lifeStyles i:nil=\"true\" />  <locations i:nil=\"true\" />  <lotacreage i:nil=\"true\" />  <office i:nil=\"true\" />  <openhouse i:nil=\"true\" />  <parkings i:nil=\"true\" />  <petPolicies i:nil=\"true\" />  <pricemax>999000000</pricemax>  <pricemin>0</pricemin>  <propertyTypes i:nil=\"true\" />  <searchAddress i:nil=\"true\" />  <sizemax>999000000</sizemax>  <sizemin>0</sizemin></searchParameters>";

		//	var validJson = "{\"baths\":\"3|3+\",\"beds\":\"3|3+\",\"pricemin\":\"0|0\",\"pricemax\":\"999000000|999000000\",\"sizemin\":\"0|0\",\"sizemax\":\"999000000|999000000\",\"keyword\":\"\"}";
			
		//	var resultJson = listingSearchFiltersBL.ToJson(validXml);
		//	//Assert
		//	Assert.AreEqual(resultJson, validJson, "Error in Test_ToJson");

		//}
		//[Test]
		//public void Test_ToJson_WhenXmlStringIsNull_ShouldReturn_EmptyString()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
		//	//Act
		//	var resultJson = listingSearchFiltersBL.ToJson(null);
		//	//Assert
		//	Assert.AreEqual(resultJson, "", "Error in Test_ToJson_WhenXmlStringIsNull_ShouldReturn_EmptyString");

		//}
		//[Test]
		//public void Test_ToJson_WhenXmlStringIsEmpty_ShouldReturn_EmptyString()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
		//	//Act
		//	var resultJson = listingSearchFiltersBL.ToJson("");
		//	//Assert
		//	Assert.AreEqual(resultJson, "", "Error in Test_ToJson_WhenXmlStringIsEmpty_ShouldReturn_EmptyString");

		//}
		//[Test]
		//public void Test_ToXml()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
			
		//	var shouldReturnXml =
		//		"<searchParametersxmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\"><bathrooms><name>3+</name><value>3</value></bathrooms><bedrooms><name>3+</name><value>3</value></bedrooms><pricemax>999000000</pricemax><pricemin>0</pricemin><sizemax>999000000</sizemax><sizemin>0</sizemin></searchParameters>";
		//	var json = "{\"baths\":\"3|3+\",\"beds\":\"3|3+\",\"pricemin\":\"0|0\",\"pricemax\":\"999000000|999000000\",\"sizemin\":\"0|0\",\"sizemax\":\"999000000|999000000\",\"keyword\":\"\"}";
		//	//Act
		//	var rKeyValuePair = listingSearchFiltersBL.ToXml(json);
		//	//Assert
		//	Assert.AreEqual(shouldReturnXml, Regex.Replace(rKeyValuePair.Value, @"\s", ""), "Error in Test_ToXml");
		//}
		//[Test]
		//public void Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
		//	//Act
		//	var rKeyValuePair = listingSearchFiltersBL.ToXml("");
		//	//Assert
		//	Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

		//}
		//[Test]
		//public void Test_ToXml_WhenJsonStringIsNull_ShouldReturn_EmptyString()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
		//	//Act
		//	var rKeyValuePair = listingSearchFiltersBL.ToXml(null);
		//	//Assert
		//	Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

		//}
		//[Test]
		//public void Test_ToXml_WhenJsonStringIsInvalid_ShouldReturn_EmptyString()
		//{
		//	//Arrange
		//	var listingSearchFiltersBL = new ListingSearchFiltersBL();
		//	//Act
		//	var rKeyValuePair = listingSearchFiltersBL.ToXml("{invalidjson");
		//	//Assert
		//	Assert.AreEqual(rKeyValuePair.Value, "", "Error in Test_ToXml_WhenJsonStringIsEmpty_ShouldReturn_EmptyString");

		//}

	}
}
