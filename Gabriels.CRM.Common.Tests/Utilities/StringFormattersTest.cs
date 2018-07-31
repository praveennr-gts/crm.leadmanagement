using NUnit.Framework;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.Common.Tests.Utilities
{
	[TestFixture]
	public class StringFormattersTest
	{
		[Test]
		public void Test_FormatAsPrice_When_No_Parameters_Specified()
		{
			//Arrange
			var priceDecimal = 1234.4321M;

			//Act
			var result = priceDecimal.FormatAsPrice();

			//Assert
			Assert.AreEqual(result, "1,234.43");
		}

		[Test]
		public void Test_FormatAsPrice_With_Currency_Symbol()
		{
			//Arrange
			var priceDecimal = 1234.4321M;

			//Act
			var result = priceDecimal.FormatAsPrice(currencySymbol: "&");

			//Assert
			Assert.AreEqual(result, "&1,234.43");
		}

		[Test]
		public void Test_FormatAsPrice_With_Multiple_Parameters_Specified()
		{
			//Arrange
			decimal priceDecimal = 1234.4321M;

			//Act
			// ReSharper disable ArgumentsStyleLiteral, ArgumentsStyleStringLiteral
			var result = priceDecimal.FormatAsPrice(decimals: 3, decimalSeparator: '_', thousandsSeparator: '-', currencySymbol: "&");
			// ReSharper restore ArgumentsStyleLiteral

			//Assert
			Assert.AreEqual(result, "&1-234_432");
		}
	}
}
