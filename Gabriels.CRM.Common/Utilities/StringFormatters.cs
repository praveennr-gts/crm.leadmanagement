using System.Globalization;

namespace Gabriels.CRM.Common.Utilities
{
	public static class StringFormatters
	{
		public static string FormatAsPrice(this decimal price, int decimals = 2, char decimalSeparator = '.', char thousandsSeparator = ',', string currencySymbol = "")
		{
			var numberFormatInfo = new NumberFormatInfo
			{
				CurrencyDecimalDigits = decimals,
				CurrencyGroupSeparator = thousandsSeparator.ToString(),
				CurrencyDecimalSeparator = decimalSeparator.ToString(),
				CurrencySymbol = currencySymbol
			};

			return price.ToString("C", numberFormatInfo);
		}
	}
}
