using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class ElasticSearchConfigurationInfo
	{
		public int IdWebsite { get; set; }
		public string Uri_Contacts { get; set; }
		public string Uri_Agents { get; set; }
		public string Uri_Listings { get; set; }
		public string Uri_ExpiredListings { get; set; }
		public string Uri_OfflineListings { get; set; }
		public string Alias_Contacts { get; set; }
		public string Alias_Agents { get; set; }
		public string Alias_Listings { get; set; }
		public string Alias_ExpiredListings { get; set; }
		public string Alias_OfflineListings { get; set; }
		public bool Enabled { get; set; }
	}
}
