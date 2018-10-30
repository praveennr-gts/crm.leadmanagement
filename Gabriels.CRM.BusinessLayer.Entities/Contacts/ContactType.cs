using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactType : IKey
	{
		public string Action { get; set; }
		public int IdContactType { get; set; }
		public String Name { get; set; }
		public string LeadType { get; set; }
		public string Key { get; set; }
	}
}
