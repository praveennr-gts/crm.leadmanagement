
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Testimonial
	{
		public string Name { get; set; }
		public DateTime DateCreated { get; set; }
		public string Comment { get; set; }
		public int? Id { get; set; }
	}
}
