using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactInfo
	{
		public string Action { get; set; }
        public int IdContact { get; set; }
        public int IdLead { get; set; }
        public int? IdParentContact { get; set; }
        public string ParentContactName { get; set; }
        public int? IdContactGroup { get; set; }
        public string ContactGroupName { get; set; }
        public int IdAccount { get; set; }
        public ContactCompanyInfo Company;
        public int IdAccountGroup { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public string Name { get; set; }
        public string Tag { get; set; }
        public string Consultant {  get;set; }
        public decimal? Budget { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public DateTime DateCreated { get; set; }
		public DateTime? Birthday { get; set; }
		public DateTime? Anniversary { get; set; }
		public DateTime? PurchaseDate { get; set; }
        public string PurchaseName { get; set; }
        public int? IdPurchaseType { get; set; }
        public bool? Active { get; set; }
        public bool? SubscribedToEmails { get; set; }
        public string ExtraInfo { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }
		public string OfficeLocation { get; set; }
		public string Website { get; set; }

		public ContactInfo[] ChildContacts { get; set; }

		public List<ContactPhoneInfo> Phones { get; set; }
		public List<ContactEmailInfo> Emails { get; set; }
		public List<ContactAddressInfo> Addresses { get; set; }
		public List<ContactListingInfo> Listings { get; set; }
		public List<ContactFamilyMemberInfo> FamilyMembers { get; set; }
		public List<ContactTypeInfo> ContactTypes { get; set; }
	}
}
