using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LeadStatus : IKey
	{
		public int IdLeadStatus { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
	}
}
