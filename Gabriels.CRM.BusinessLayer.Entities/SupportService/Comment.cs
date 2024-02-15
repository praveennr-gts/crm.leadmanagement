using System;

namespace Gabriels.CRM.BusinessLayer.Entities.SupportService
{
	public class Comment
	{
		public int IdAppUser { get; set; }

		public int IdTicket { get; set; }

		public int IdComment { get; set; }

		public string Text { get; set; }

		public string AttachedName { get; set; }

		public string AttachedUrl { get; set; }

		public DateTime DateCreated { get; set; }

		public DateTime? DateUpdated { get; set; }
	}
}
