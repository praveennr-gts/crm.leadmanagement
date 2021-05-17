using System;
using System.Collections.Generic;
using Gabriels.CRM.Common.HttpContextInfo;
using Microsoft.Net.Http.Headers;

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

		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public WebsiteConfigurationProvider(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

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
				if (_httpContextInfoProvider.Current?.Request == null) return false;

				return _httpContextInfoProvider.Current.Request.Headers[HeaderNames.UserAgent].ToString().ToLowerInvariant().Contains(mobileHeader);
			}
		}
	}
}