namespace Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool
{
	public class AdminToolAgent
	{
		public int IdAppUser { get; set; }
		
		public string IdAgent { get; set; }
		
		public int IdAccountGroup { get; set; }
		
		public int IdAccount { get; set; }


		public string FirstName { get; set; }

		public string LastName { get; set; }
		
		public string AgentTitle { get; set; }

		public string AgentProfile { get; set; }

		public string ProfilePhoto { get; set; }

		public string AgentLogo { get; set; }


		public AdminToolContactInfo ContactInfo { get; set; }

		public AdminToolSocialMedia SocialMedia { get; set; }

		public AdminToolAddress Address { get; set; }

		public AdminToolVideo[] Videos { get; set; }

		public AdminToolSupercedeFlags SupercedeFlags { get; set; }
	}
}
