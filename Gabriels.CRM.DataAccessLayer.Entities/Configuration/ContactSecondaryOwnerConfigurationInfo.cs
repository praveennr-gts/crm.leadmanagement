using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Slapper;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class ContactSecondaryOwnerConfigurationInfo
	{
		public int IdWebsite { get; set; }
		[AutoMapper.Id]
		public String AssignmentType { get; set; }
		public IEnumerable<PermissionInfo> Permissions { get; set; }
	}
}
