using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class Contact
	{
		public string Action { get; set; }
        public int IdContact { get; set; }
        public int IdLead { get; set; }
        public int? IdParentContact { get; set; }
        public string ParentContactName { get; set; }
        public int? IdContactGroup { get; set; }
        public string ContactGroupName { get; set; }
        public int IdAccount { get; set; }
        public ContactCompany Company;
        public int IdAccountGroup { get; set; }
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public string Name { get; set; }
        public string Tag { get; set; }
        public string Consultant {  get;set; }
        public decimal? Budget { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string DateCreated { get; set; }
        public string Birthday { get; set; }
        public string Anniversary { get; set; }
        public string PurchaseDate { get; set; }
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

		public Contact[] ChildContacts { get; set; }

		public List<ContactPhone> Phones { get; set; }
		public List<ContactEmail> Emails { get; set; }
		public List<ContactAddress> Addresses { get; set; }
		public List<ContactListing> Listings { get; set; }
		public List<ContactFamilyMember> FamilyMembers { get; set; }
		public List<ContactType> ContactTypes { get; set; }
	}
}
