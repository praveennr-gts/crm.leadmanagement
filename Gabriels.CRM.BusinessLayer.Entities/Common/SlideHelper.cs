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

		public static IEnumerable<Slide> ProcessListingSlidesFromFeed(IEnumerable<Slide> listingSlides)
		{
			var slides = listingSlides.ToList();
			foreach (var slide in slides)
			{
				if (slide.IdSlide == 0)
				{
					slide.IdSlide = GetAllDigitsAsLong(slide.IdListing);
				}

				slide.Active = "N";
				slide.Type = SlideType.listing.ToString();
			}

			return slides;
		}

		/// <summary>
		/// Getting the listing's id as an input, this method extract some integer to be used as a unique identifier for the listing, as IdSlide
		/// </summary>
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
