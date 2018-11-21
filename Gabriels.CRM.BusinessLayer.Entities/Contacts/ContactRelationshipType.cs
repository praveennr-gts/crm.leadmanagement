using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactRelationshipType : IKey
	{
		public int IdContactRelationshipType { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
	}
}
