using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class ContactSecondaryOwnerConfiguration
	{
		public int IdWebsite { get; set; }
		public String AssignmentType { get; set; }
		public IEnumerable<Permission> Permissions { get; set; }
	}
}
