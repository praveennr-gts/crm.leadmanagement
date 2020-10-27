using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Web;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Utilities
{
	public class SiteSettings
	{
		// collection of website domains
		private static readonly ConcurrentDictionary<string, int> WebsiteDomains = new ConcurrentDictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);
		// collection of website settings per id website
		private static readonly ConcurrentDictionary<int, SiteSettings> WebsiteSettings = new ConcurrentDictionary<int, SiteSettings>();

		public static SiteSettings Current
		{
			get
			{
				// check if context is available
				if (HttpContext.Current == null)
					throw new Exception("Cannot identify website from request when not in a HTTP context");

				// get default site settings
				var defaultSiteSettings = WebsiteSettings.GetOrAdd(0, GetWebsiteSettingsFromIdWebsite);

				int currentIdWebsite;

				// if a user is logged in
				if (AuthenticationManager.CurrentUser != null)
				{
					// get the IdWebsite from the user's settings
					currentIdWebsite = AuthenticationManager.CurrentUser.Website.IdWebsite;
				}
				else
				{
					// get the host name from the request
					var domainName = HttpContext.Current.Request.Headers[HttpRequestHeader.Host.ToString()];

					// get the website with settings based on the current request domain
					// if not found, return default id website (0)
					currentIdWebsite = WebsiteDomains.GetOrAdd(domainName, domain => GetIdWebsiteFromDomain(domain) ?? 0);
				}

				if (currentIdWebsite == 0)
				{
					return defaultSiteSettings;
				}

				// add the website settings to the collection of website settings
				return WebsiteSettings.GetOrAdd(currentIdWebsite, idWebsite =>
				{
					var currentSiteSettings = GetWebsiteSettingsFromIdWebsite(idWebsite);

					// if this website doesn't have settings defined
					if (currentSiteSettings == null)
					{
						return defaultSiteSettings;
					}

					// extend site settings with defaults from the default website
					if (string.IsNullOrEmpty(currentSiteSettings.Theme))
					{
						currentSiteSettings.Theme = defaultSiteSettings.Theme;
					}

					return currentSiteSettings;
				});
			}
		}

		public static string GetConfiguration()
		{
			return Current.Configuration;
		}

		public int IdWebsite { get; }
		public int IdAccount { get; private set; }
		public int IdAccountGroup { get; private set; }
		public string Name { get; private set; }
		public string Title { get; private set; }
		public string Theme { get; private set; }
		public string LogoUrl { get; private set; }
		public string LoginBackgroundImageUrl { get; private set; }
		public string LoginPageLayout { get; private set; }
		public int BrandingHeight { get; private set; }
		public string FavIconUrl { get; private set; }
		public string GoogleMapKey { get; private set; }
		private string Configuration { get; set; }
		public string AgentHelpIconInfo { get; set; }
		public string EmailServiceUrl { get; set; }
		public string AdminV4SSOUrl { get; set; }

		private SiteSettings(int idWebsite)
		{
			IdWebsite = idWebsite;
		}

		/// <summary>
		/// Helper method to get the id of a website from its domain.
		/// </summary>
		/// <param name="domainName">The domain of the website.</param>
		/// <returns>An <see cref="int"/> representing the id of the website that corresponds to the <paramref name="domainName"/> passed in.</returns>
		private static int? GetIdWebsiteFromDomain(string domainName)
		{
			try
			{
				// call the SP passing in the current website domain name
				var websiteDataReader = DbHelperSQL.RunProcedure("usp_Configuration_GetIdWebsiteByDomain", new IDataParameter[] { new SqlParameter("@Domain", domainName) });

				// if a website was identified
				if (websiteDataReader.HasRows && websiteDataReader.Read())
				{
					return Convert.ToInt32(websiteDataReader["IdWebsite"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("GetWebsiteFromDomain for '{0}' failed.", domainName), ex));
			}

			return null;
		}

		/// <summary>
		/// Helper method that gets the <see cref="SiteSettings"/> for the <paramref name="idWebsite"/> specified.
		/// </summary>
		/// <param name="idWebsite">The id of the website for which to get the <see cref="SiteSettings"/></param>
		/// <returns>A <see cref="SiteSettings"/> instance representing the settings for the website identified by <paramref name="idWebsite"/>.</returns>
		private static SiteSettings GetWebsiteSettingsFromIdWebsite(int idWebsite)
		{
			try
			{
				// call the SP passing in the id website
				var websiteDataReader = DbHelperSQL.RunProcedure("usp_Configuration_GetWebsiteSettingsById", new IDataParameter[] { new SqlParameter("@IdWebsite", idWebsite) });

				// if a website was found
				if (websiteDataReader.HasRows && websiteDataReader.Read())
				{
					// return the site settings
					return new SiteSettings(Convert.ToInt32(websiteDataReader["IdWebsite"]))
					{
						Name = Convert.ToString(websiteDataReader["Name"]),
						Title = Convert.ToString(websiteDataReader["Title"]),
						IdAccount = Convert.ToInt32(websiteDataReader["IdAccount"]),
						IdAccountGroup = Convert.ToInt32(websiteDataReader["IdAccountGroup"]),
						Theme = Convert.ToString(websiteDataReader["ThemeName"]),
						LogoUrl = Convert.ToString(websiteDataReader["LogoUrl"]),
						LoginBackgroundImageUrl = Convert.ToString(websiteDataReader["LoginBackgroundImageUrl"]),
						LoginPageLayout = Convert.ToString(websiteDataReader["LoginPageLayout"]),
						BrandingHeight = Convert.ToInt32(websiteDataReader["BrandingHeight"] != DBNull.Value ? websiteDataReader["BrandingHeight"] : 0),
						FavIconUrl = Convert.ToString(websiteDataReader["FavIconUrl"]),
						GoogleMapKey = Convert.ToString(websiteDataReader["GoogleMapKey"]),
						Configuration = Convert.ToString(websiteDataReader["Configuration"]),
						AgentHelpIconInfo = Convert.ToString(websiteDataReader["AgentHelpIconInfo"]),
						EmailServiceUrl = Convert.ToString(websiteDataReader["EmailServiceUrl"]),
						AdminV4SSOUrl = Convert.ToString(websiteDataReader["AdminV4SSOUrl"])
					};
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("GetWebsiteFromIdWebsite for '{0}' failed.", idWebsite), ex));
			}

			return null;
		}
	}
}