using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	public static class SlideHelper
	{
		private static readonly Random Random = new Random();

		/// <summary>
		/// Process the available listings from the current feed.
		/// </summary>
		/// <param name="listingSlides"></param>
		/// <returns>a list of listings slides from the current feed</returns>
		public static IEnumerable<Slide> ProcessListingSlidesFromFeed(IEnumerable<Slide> listingSlides)
		{
			var slides = listingSlides.ToList();
			foreach (var slide in slides)
			{
				if (slide.IdSlide == 0)
				{
					slide.IdSlide = GetIdSlideFromIdListing(slide.IdListing);
				}

				slide.Active = SlideActiveFlag.Inactive;
				slide.Type = SlideType.listing.ToString();
			}

			return slides;
		}

		/// <summary>
		/// Getting the listing's id as an input, this method extract some integer to be used as a unique identifier for the listing, as IdSlide
		/// </summary>
		/// This was replaced by <see cref="GetIdSlideFromIdListing"/>
		/// <example>
		///		| Input                        | Output      |
		///		| ---------------------------- | ----------- |
		///		| '815-l-815-11_63119'         | '63119'     |
		///		| '5321-l-1-crm202220251218el' | '532151218' |
		///		| '12-l-x-abc354'              | '354'       |
		///		| 'abc-def'                    | '-1'        |
		/// </example>
		/// <param name="input"></param>
		/// <returns></returns>
		[Obsolete]
		public static int GetLastDigitsAsInt(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
			{
				return -1;
			}

			//normal ES feed logic: take trailing digits
			var trailingMatch = Regex.Match(input, @"(\d+)$");
			if (trailingMatch.Success &&
			    int.TryParse(trailingMatch.Value, out var trailingResult))
			{
				return trailingResult;
			}

			//manual entered listings - fallback logic

			//step 1 - extract first digits in the string (up to 5)

			//captures the first sequence containing up to 2 digits, ignoring non-digits in between
			var firstPartMatch = Regex.Match(input, @"\d(?:\D*\d){0,1}");
			var firstPart = firstPartMatch.Success
				//strips non-digits without manual iteration
				? Regex.Replace(firstPartMatch.Value, @"\D", "")
				: string.Empty;

			// step 2 - extract the all the digits after the last "-"

			// matches the last - in the string and captures digits that follow it
			var secondPartMatch = Regex.Match(input, @"-(?!.*-).*?(\d+)");
			var secondPart = secondPartMatch.Success
				? secondPartMatch.Groups[1].Value
				: string.Empty;

			// take up to last 4 digits (no enforcement)
			if (secondPart.Length > 4)
			{
				secondPart = secondPart.Substring(secondPart.Length - 4);
			}

			// step 3 - append a random 2-digit number (10–99)
			int randomNumber;
			lock (Random) // Random is NOT thread-safe
			{
				randomNumber = Random.Next(10, 100);
			}

			var thirdPart = randomNumber.ToString("D2");

			var combined = firstPart + secondPart + thirdPart;

			return !string.IsNullOrWhiteSpace(combined) &&
			       int.TryParse(combined, out var fallbackResult)
				? fallbackResult
				: -1;
		}

		/// <summary>
		/// Getting the listing's id as an input, this method extract some integer to be used as a unique identifier for the listing, as IdSlide
		/// </summary>
		/// <example>
		///		| Input                          | Output      |
		///		| ------------------------------ | ----------- |
		///		| '5321-l-1-crm2019720261218el'  | '20197'     |
		///		| '815-l-815-11_163119'          | '511163119' |
		///		| '12-l-x-abc354'                | '12354'     |
		///		| 'abc-def-1'                    | '1'         |
		///		| '12-asd-asd'                   | '12'	       |
		///		| 'abc-def'                      | '-1'        |
		/// </example>
		/// <param name="input"></param>
		/// <returns></returns>
		public static int GetIdSlideFromIdListing(string input)
		{
			// If the input string is null, empty, or whitespace, we cannot extract any digits.
			if (string.IsNullOrWhiteSpace(input))
			{
				return -1;
			}

			// ----------------------------------------------------------------------
			// CASE 1
			// Pattern for manually created listings that contain "crm" and end with "el"
			// Example: 5321-l-1-crm2019720261218el
			// ----------------------------------------------------------------------

			// Check if the string contains "crm" and ends with "el"
			if (input.Contains("crm") && input.EndsWith("el"))
			{
				// Extract digits located between "crm" and "el"
				// Example match: crm2019720261218el → capture group = 2019720261218
				var match = Regex.Match(input, @"crm(\d+)el");

				if (match.Success)
				{
					// Step 1: Get the digits captured between crm and el
					var digits = match.Groups[1].Value;

					// Step 2: Remove the last 8 digits from that sequence (the entered date digits => 20261218)
					// This strips timestamp-like suffixes used in manually created IDs
					if (digits.Length > 8)
					{
						digits = digits.Substring(0, digits.Length - 8);

						// Step 3: Limit the value to the last 9 digits to stay within Int32 range
						if (digits.Length > 9)
						{
							digits = digits.Substring(digits.Length - 9);
						}

						// Step 4: Attempt to convert the result to Int32
						if (int.TryParse(digits, out var result))
						{
							return result;
						}
					}
				}
			}

			// ----------------------------------------------------------------------
			// CASE 2
			// Standard feed listing format that ends with a digit and contains 'l'
			// Example: 815-l-815-11_163119
			// ----------------------------------------------------------------------

			// Ensure the last character is a digit and the string contains 'l'
			if (char.IsDigit(input[input.Length - 1]) && input.Contains("l"))
			{
				// Step 1: Take substring starting from the first occurrence of 'l'
				// Example: l-815-11_163119
				var substring = input.Substring(input.IndexOf('l'));

				// Step 2: Remove all non-digit characters
				// Result: 81511163119
				var digits = Regex.Replace(substring, @"\D", "");

				// Step 3: Limit the value to the last 9 digits to stay within Int32 range
				if (digits.Length > 9)
				{
					digits = digits.Substring(digits.Length - 9);
				}

				// Step 4: Attempt to convert the result to Int32
				if (int.TryParse(digits, out var result))
				{
					return result;
				}
			}

			// ----------------------------------------------------------------------
			// FALLBACK CASE
			// If none of the specific patterns match, extract digits from the whole string
			// ----------------------------------------------------------------------

			// Step 1: Remove all non-digit characters from the entire string
			var allDigits = Regex.Replace(input, @"\D", "");

			// Step 2: If the string contained no digits, return -1
			if (string.IsNullOrEmpty(allDigits))
			{
				return -1;
			}

			// Step 3: Limit the value to the last 9 digits to stay within Int32 range
			if (allDigits.Length > 9)
			{
				allDigits = allDigits.Substring(allDigits.Length - 9);
			}

			// Step 4: Attempt to convert the result to Int32
			return int.TryParse(allDigits, out var fallbackResult)
				? fallbackResult
				: -1;
		}

		/// <summary>
		/// Getting the listing's id as an input, this method extract a long value to be used as a unique identifier for the listing, as IdSlide
		/// </summary>
		/// <example>
		///		| Input                        | Output              |
		///		| ---------------------------- | ------------------- |
		///		| '815-l-815-11_63119'         | '8158151163453'     |
		///		| '5321-l-1-crm202220251218el' | '83211202220251218' |
		///		| '12-l-x-abc354'              | '12354'             |
		///		| 'abc12d3e4'				   | '1234'              |
		///		| 'abc-def'                    | '-1'                |
		/// </example>
		/// <param name="input"></param>
		/// <returns></returns>
		public static long GetAllDigitsAsLong(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return -1;
			}

			var digits = new string(input.Where(char.IsDigit).ToArray());

			return long.TryParse(digits, out var result) ? result : -1;
		}
	}
}
