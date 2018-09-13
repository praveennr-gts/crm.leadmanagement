using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.MassEmail
{
	public class MassEmailContactStats
	{
		public int IdContact { get; set; }

		public string Email { get; set; }

		public string Name { get; set; }

		public string Phone { get; set; }

		public int ValidationStatus { get; set; }

		public int IdCampaignEmailImpression { get; set; }

		public int  IdCampaignEmail { get; set; }

		public int IdCampaign { get; set; }

		public IEnumerable<KeyValuePair<string, int>> ClickThroughUrlStats { get; set; }
	}
}
