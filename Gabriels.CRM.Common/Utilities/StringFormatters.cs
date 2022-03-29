using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Gabriels.CRM.Common.Utilities
{
	public static class StringFormatters
	{
		public static string FormatAsPrice(this decimal price, int decimals = 2, char decimalSeparator = '.',
			char thousandsSeparator = ',', string currencySymbol = "")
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
			=> string.Join(" ", strings.Where(s => !string.IsNullOrEmpty(s)));

		public static string PopulateString(this string initialValue, bool? extraValue)
			=> string.IsNullOrWhiteSpace(initialValue)
				? extraValue == null
					? string.Empty
					: extraValue.Value 
						? "true" 
						: "false"
				: initialValue;

		public static string PopulateString(this string initialValue, DateTime? extraValue)
			=> string.IsNullOrWhiteSpace(initialValue)
				? extraValue == null || extraValue == default(DateTime) || extraValue == DateTime.MinValue
					? string.Empty
					: extraValue.ToString()
				: initialValue;

		public static string PopulateString(this string initialValue, decimal? extraValue)
			=> string.IsNullOrWhiteSpace(initialValue)
				? extraValue == null
					? string.Empty
					: extraValue.ToString()
				: initialValue;

		public static string PopulateString(this string initialValue, int? extraValue)
			=> string.IsNullOrWhiteSpace(initialValue)
				? extraValue == null
					? string.Empty
					: extraValue.ToString()
				: initialValue;

		public static string PopulateString(this string initialValue, string extraValue)
			=> string.IsNullOrWhiteSpace(initialValue)
				? extraValue
				: initialValue;
	}
}
