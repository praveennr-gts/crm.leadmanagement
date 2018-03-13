using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace LeadManagement.Utilities
{
	public class WebsiteTranslations
	{
		// regular exp to identify tokens
		private static readonly Regex TokenRegex = new Regex("##(.+?)#(escape-(double|single|both))?#",
			RegexOptions.Compiled | RegexOptions.IgnoreCase);

		// static collection with the token values for all websites
		private static readonly ConcurrentDictionary<int, IReadOnlyDictionary<string, string>> WebsiteTranslationCollection =
			new ConcurrentDictionary<int, IReadOnlyDictionary<string, string>>();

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
			// get website tokens
			var websiteTokens = WebsiteTranslationCollection.GetOrAdd(idWebsite, GetWebsiteTokens);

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

		private static ReadOnlyDictionary<string, string> GetWebsiteTokens(int idWebsite)
		{
			// get default tokens
			var defaultTokens = WebsiteTranslationCollection.GetOrAdd(0, id => GetTokensFromFile("~/Includes/tokens/default.json"));

			// get website tokens
			var websiteTokens = GetTokensFromFile(string.Format(@"~/Includes/tokens/{0}.json", idWebsite));

			// merge default tokens and website custom tokens, and return a read-only dictionary from the resulting collection of key/value pair
			return new ReadOnlyDictionary<string, string>(websiteTokens.Concat(defaultTokens.Where(kvp => !websiteTokens.Keys.Contains(kvp.Key))).ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
		}

		private static ReadOnlyDictionary<string, string> GetTokensFromFile(string filePath)
		{
			// get the default tokens file path
			var defaultTokensFilePath = System.Web.Hosting.HostingEnvironment.MapPath(filePath);

			// if file doesn't exist, return an empty dictionary
			if (defaultTokensFilePath == null || !File.Exists(defaultTokensFilePath))
				return new ReadOnlyDictionary<string, string>(new Dictionary<string, string>());

			// deserialize JSON directly from a file
			using (var file = File.OpenText(defaultTokensFilePath))
			{
				var serializer = new JsonSerializer();
				var data = (Dictionary<string, string>)serializer.Deserialize(file, typeof(Dictionary<string, string>));

				return new ReadOnlyDictionary<string, string>(data);
			}
		}
	}
}