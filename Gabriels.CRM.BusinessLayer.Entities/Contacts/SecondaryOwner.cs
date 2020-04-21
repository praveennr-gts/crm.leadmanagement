using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SecondaryOwner
	{
		public SecondaryOwner()
		{
			DateAssigned = DateTime.Now;
		}

		public int IdAppUser { get; set; }

		public string IdAgent { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string AccountHierarchy { get; set; }

		public string AssignmentType { get; set; }

		public DateTime DateAssigned { get; set; }
	}
}