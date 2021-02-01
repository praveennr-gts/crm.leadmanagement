using System;
using System.Collections.Generic;
using System.Web;

namespace Gabriels.CRM.Common.Configuration
{
	public class WebsiteConfigurationProvider : IWebsiteConfigurationProvider
	{
		private readonly Lazy<Dictionary<int, int>> WebsiteOverrideLookup = new Lazy<Dictionary<int, int>>(() => new Dictionary<int, int>
		{
			{ 288, 561 },
			{ 398, 561 }
		});

		private const string mobileHeader = "mobile";
		
		public int GetOverrideIdWebsite(int idWebsite)
		{
			return WebsiteOverrides.ContainsKey(idWebsite) ? WebsiteOverrides[idWebsite] : idWebsite;
		}

		public IReadOnlyDictionary<int, int> WebsiteOverrides
		{
			get { return WebsiteOverrideLookup.Value; }
		}

		public bool IsMobile
		{
			get
			{
				if (HttpContext.Current == null || HttpContext.Current.Request == null) return false;

				return HttpContext.Current.Request.Browser.IsMobileDevice || (HttpContext.Current.Request.UserAgent?.ToLowerInvariant().Contains(mobileHeader) ?? false);
			}
		}
	}
}