namespace Gabriels.CRM.DataAccessLayer.Entities.SSOUrlProvider
{
	public class SSOCredentialsInfo
	{
		public string Login { get; set; } //toolkitcma loging - seems the same as email address

		public string UserID { get; set; } //unique agent identifier for toolkitcma
		public string AgentLinkID { get; set; } //unique agent identifier for xpressdocs
		public string OLRAgentId { get; set; }
		public string UserType { get; set; } //xpressdocs "Agent", "Office" or "Company"
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string EmailAddress { get; set; }
		public string OfficeName { get; set; } //toolkitcma only 

		public string CompanyID { get; set; } //xpressdocs only
		public string OfficeLinkId { get; set; } //xpressdocs only
		public string OfficeAddress1 { get; set; }
		public string OfficeCity { get; set; }
		public string OfficeState { get; set; }
		public string OfficeZip { get; set; }
		public string OfficeCountry { get; set; } //xpressdocs 2 letter country code?
		public string OfficePhone { get; set; }
		public string OfficeFax { get; set; }
		public string CellPhoneMobile { get; set; }

		public string Agent_Photo { get; set; }
		public bool IsValid { get; set; }
	}
}
