using System;
using System.Collections.Generic;

namespace Gabriels.CRM.Common.Configuration
{
	public class WebsiteConfigurationProvider : IWebsiteConfigurationProvider
	{
		private readonly Lazy<Dictionary<int, int>> WebsiteOverrideLookup = new Lazy<Dictionary<int, int>>(() => new Dictionary<int, int>
		{
			{ 288, 561 },
			{ 398, 561 }
		});

		public IReadOnlyDictionary<int, int> WebsiteOverrides
		{
			get { return WebsiteOverrideLookup.Value; }
		}

		public int GetOverrideIdWebsite(int idWebsite)
		{
			return WebsiteOverrides.ContainsKey(idWebsite) ? WebsiteOverrides[idWebsite] : idWebsite;
		}
	}
}