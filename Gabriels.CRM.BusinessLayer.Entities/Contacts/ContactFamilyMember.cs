using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactFamilyMember
	{
		public string Action { get; set; }
		public int? IdContactConverted { get; set; }
		public int IdContactFamilyMember { get; set; }
		public string Name { get; set; }
		public int IdContactRelationshipType { get; set; }
		public IEnumerable<int> ContactTypeIds { get; set; }
		public string Birthday { get; set; }
		public string Notes { get; set; }
	}
}
