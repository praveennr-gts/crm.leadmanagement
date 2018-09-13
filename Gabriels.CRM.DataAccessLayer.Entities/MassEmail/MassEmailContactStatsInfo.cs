using System;
using System.Collections;
using System.Collections.Generic;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.MassEmail
{
	public class MassEmailContactStatsInfo
	{
		[AutoMapper.Id]
		public int IdContact { get; set; }

		public string Email { get; set; }

		public string Name { get; set; }

		public string Phone { get; set; }

		public int ValidationStatus { get; set; }

		public int IdCampaignEmailImpression { get; set; }

		public int  IdCampaignEmail { get; set; }

		public int IdCampaign { get; set; }

		public IEnumerable<string> ClickThroughUrls { get; set; }
		
	}
}
