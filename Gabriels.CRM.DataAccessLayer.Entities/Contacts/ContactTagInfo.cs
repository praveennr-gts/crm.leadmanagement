using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactTagInfo
	{
		public string Action { get; set; }
		public int IdTag { get; set; }
		public string Name { get; set; }
		public bool IsPredefined { get; set; }
		public bool IsCompany { get; set; }
		public bool IsRestricted { get; set; }
		public int? NumberOfContacts { get; set; }
	}
}
