using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LeadType : IKey
	{
		public int IdLeadType { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
	}
}
