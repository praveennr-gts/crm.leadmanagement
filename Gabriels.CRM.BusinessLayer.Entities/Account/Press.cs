
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Press
	{
		public string Title { get; set; }
		public string Image { get; set; }
		public string Description { get; set; }
		public string Source { get; set; }
		public string Url { get; set; }
		public DateTime DateCreated { get; set; }
		public int? Id { get; set; }
	}
}
