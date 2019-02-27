using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class ContactSecondaryOwnerConfigurationInfo
	{
		public int IdWebsite { get; set; }
		public String AssignmentType { get; set; }
		public IEnumerable<PermissionInfo> Permissions { get; set; }
	}
}
