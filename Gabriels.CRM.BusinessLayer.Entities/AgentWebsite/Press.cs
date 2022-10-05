using System;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	public class Press
	{
		public int? Id { get; set; }

		public string Title { get; set; }

		public DateTime DatePosted { get; set; }

		public string Text { get; set; }

		public string Source { get; set; }

		public string Url { get; set; }

		public string Image { get; set; }
	}
}
