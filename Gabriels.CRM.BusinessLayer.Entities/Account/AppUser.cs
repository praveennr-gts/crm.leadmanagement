using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class AppUser
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int IdAppUser { get; set; }

		public string Email { get; set; }
		public string IdRecord { get; set; }
		public string ContactMobile { get; set; }
		public string ContactEmail { get; set; }
		public string ContactWebsite { get; set; }
		public string AgentPhoto { get; set; }
		public int? IdWebsite { get; set; }

		public string ContextName { get; set; }
		public int RecordType { get; set; }
		public string RecordTypeDisplay { get; set; }
		public bool Active { get; set; }
		public bool LeadRoutingEnabled { get; set; }
		public bool AllowLoginUserFullControl { get; set; }
		public string TemplateHeaderLogo { get; set; }
		public string ReplyToEmail { get; set; }

		public AppUser()
		{
			AllowLoginUserFullControl = false;
		}
	}
}