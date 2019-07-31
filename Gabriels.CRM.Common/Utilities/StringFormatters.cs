using System.Collections.Generic;
using System.Globalization;
using System.Linq;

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

		public static string JoinStrings(IEnumerable<string> strings)
		{
			return string.Join(" ", strings.Where(s => !string.IsNullOrEmpty(s)));
		}
	}
}
