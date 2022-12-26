using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactFamilyMemberInfo
	{
		public string Action { get; set; }
		public int? IdContactConverted { get; set; }
		public int IdContactFamilyMember { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int IdContactRelationshipType { get; set; }
		public string RelationshipType { get; set; }
		public string ContactsTypes { get; set; }
		public DateTime? Birthday { get; set; }
		public string Notes { get; set; }
		public string Email { get; set; }
	}
}
