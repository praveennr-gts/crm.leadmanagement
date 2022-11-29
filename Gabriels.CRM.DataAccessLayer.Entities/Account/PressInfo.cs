
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class PressInfo
	{
		public int? Id { get; set; }
		
		public string Title { get; set; }

		public DateTime DateCreated { get; set; }

		public string Description { get; set; }

		public string Source { get; set; }

		public string Url { get; set; }

		public string Image { get; set; }
	}
}
