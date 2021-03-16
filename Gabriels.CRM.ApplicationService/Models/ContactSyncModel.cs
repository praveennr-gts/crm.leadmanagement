using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.ApplicationService.Models
{
	public class ContactSyncModel
	{
		public int IdContactChangeLog { get; set; }

		public int IdContact { get; set; }

		public string Action { get; set; }
	}
}