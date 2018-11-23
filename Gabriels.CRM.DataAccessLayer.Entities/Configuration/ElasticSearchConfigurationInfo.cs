using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class ElasticSearchConfigurationInfo
	{
		public int IdWebsite { get; set; }
		public String Uri { get; set; }
		public string Alias { get; set; }
		public bool Enabled { get; set; }
	}
}
