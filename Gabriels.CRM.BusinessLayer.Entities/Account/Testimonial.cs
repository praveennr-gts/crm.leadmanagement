using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Testimonial
	{
		public int? Id { get; set; }
		public string Name { get; set; }
		public string DateCreated { get; set; }
		public string Comment { get; set; }
	}
}
