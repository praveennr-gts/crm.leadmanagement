using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.SupportService
{
	public class RoundRobinUserInfo
	{
		public int? OrderNo { get; set; }
		
		public int? IdAppUser { get; set; }

		public string Username { get; set; }

		public bool? IsAvailable { get; set; }

		public DateTime? AwayFrom { get; set; }

		public DateTime? AwayTo { get; set; }

		public int? TicketsCount { get; set; }
	}
}
