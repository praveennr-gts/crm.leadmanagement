using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactGroup
	{
		public int IdContactGroup { get; set; }
		public String Name { get; set; }
		public String Description { get; set; }
		public bool IsShared { get; set; }
		public bool IsRestricted { get; set; }
	}
}