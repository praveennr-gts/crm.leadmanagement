using System.Collections.Generic;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Authorization
{
	public class ContextInfo
	{
		[AutoMapper.Id]
		public int IdAppUserContext { get; set; }

		public int IdAppUser { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string AccountHierarchy { get; set; }

		public IEnumerable<ContextAccountInfo> ContextAccounts { get; set; }
		
		public string IdAgent { get; set; }

		public string Name { get; set; }

		public bool IsDefault { get; set; }

		public bool IsActive { get; set; }

		public IEnumerable<RoleInfo> Roles { get; set; }

		public string Dashboard { get; set; }

		public bool IsTeamLeader { get; set; }

		public bool IsDataLinkCompleted { get; set; }

		public bool DoNotResendVerificationEmail { get; set; }

		public bool DoNotShowPrimaryServiceAreaModel { get; set; }
	}
}
