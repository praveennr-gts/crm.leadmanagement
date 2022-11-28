using System;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	public class Testimonial
	{
		public int? Id { get; set; }

		public string Title { get; set; }

		public DateTime DatePosted { get; set; }

		public string Text { get; set; }
	}
}
