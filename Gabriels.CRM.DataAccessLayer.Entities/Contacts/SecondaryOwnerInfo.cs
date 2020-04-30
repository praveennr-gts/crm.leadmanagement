using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class SecondaryOwnerInfo
	{
		public int IdAppUser { get; set; }

		public string IdAgent { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string AccountHierarchy { get; set; }

		public string AssignmentType { get; set; }

		public DateTime DateAssigned { get; set; }
	}
}