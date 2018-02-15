using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CsvHelper;

namespace LeadManagement.Utilities
{
	public class WebsiteTranslations
	{
		// regular exp to identify tokens
		private static readonly Regex TokenRegex = new Regex("##(.+?)#(escape-(double|single|both))?#", RegexOptions.Compiled | RegexOptions.IgnoreCase);

		// static collection with the token values for all websites
		private static readonly ConcurrentDictionary<int, IReadOnlyDictionary<string, string>> WebsiteTranslationCollection = new ConcurrentDictionary<int, IReadOnlyDictionary<string, string>>();

		// hide constructor
		private WebsiteTranslations()
		{

		}



		/// <summary>
		/// Gets the value of a token for the requested website.
		/// </summary>
		/// <param name="idWebsite">The website to get the token value for.</param>
		/// <param name="token">The token to get the value for.</param>
		/// <returns>A <see cref="string"/> with the <paramref name="token"/> value for the requested <paramref name="idWebsite"/>.</returns>
		public static string GetTokenValue(int idWebsite, string token)
		{
			var websiteTokens = WebsiteTranslationCollection.GetOrAdd(idWebsite, id =>
			{
				var data = new Dictionary<string, string>();

				// TODO: load the translation data for idWebsite
				return new ReadOnlyDictionary<string,string>(data);
			});

			string returnValue;
			// try to get a value, if it exists
			if (!websiteTokens.TryGetValue(token, out returnValue))
			{	
				// otherwise return the token
				returnValue = token;
			}
			
			return returnValue;
		}

		/// <summary>
		/// Process text and replace all tokens with their corresponding values.
		/// </summary>
		/// <param name="idWebsite">The website to get use token values from.</param>
		/// <param name="text">The text to process for tokens.</param>
		/// <returns>A <see cref="string"/> containing processed text where all tokens have been replaced with their corresponding values for the requested <paramref name="idWebsite"/>.</returns>
		public static string ProcessText(int idWebsite, string text)
		{
			return TokenRegex.Replace(text, match =>
			{
				// get the token value
				var tokenValue = GetTokenValue(idWebsite, match.Groups[1].Value);

				// check if any escaping needed
				if (match.Groups[2].Success)
				{
					// get the escape type
					var escapeType = match.Groups[3].Value.ToLower();

					// if single quotes should be escaped
					if (escapeType.Equals("single") || escapeType.Equals("both"))
					{
						tokenValue = tokenValue.Replace("'", "\\'");
					}

					// if double quotes should be escaped
					if (escapeType.Equals("double") || escapeType.Equals("both"))
					{
						tokenValue = tokenValue.Replace("\"", "\\\"");
					}
				}

				return tokenValue;
			});
		}
	}
}