using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.MassEmail
{
	public class MassEmailContactStats
	{
		public int IdContact { get; set; }

		public string Email { get; set; }

		public string Phone { get; set; }

		public int ValidationStatus { get; set; }

		public int IdCampaignEmailImpression { get; set; }

		public int  IdCampaignEmail { get; set; }

		public int IdCampaign { get; set; }

		public DateTime DateLogged { get; set; }

		public IEnumerable<string> ClickThroughUrls { get; set; }


	}
}
