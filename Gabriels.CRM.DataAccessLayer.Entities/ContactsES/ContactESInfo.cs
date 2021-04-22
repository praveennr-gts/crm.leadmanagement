using Nest;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	[JsonObject(Title = "contact")]
	[Nest.ElasticsearchType(IdProperty = "Id", RelationName = "contact")]
	public class ContactESInfo
	{
		public ContactESInfo()
		{
			IsSubscribedToEmails = true;
			UnsubscribedFrom = new List<string>();
		}

		[JsonProperty("id")]
		public int Id { get; set; }

		[JsonProperty("idLead")]
		public int IdLead { get; set; }

		[JsonProperty("idParentContact")]
		public int? IdParentContact { get; set; }

		[JsonProperty("idAgent")]
		public string IdAgent { get; set; }

		[JsonProperty("idAccount", DefaultValueHandling = DefaultValueHandling.Include)]
		public int? IdAccount { get; set; }

		[JsonProperty("idAccountGroup")]
		public int IdAccountGroup { get; set; }

		[JsonProperty("account")]
		public string Account { get; set; }

		[JsonProperty("firstName")]
		public string FirstName { get; set; }

		[JsonProperty("lastName")]
		public string LastName { get; set; }

		[JsonProperty("fullName")]
		public string FullName { get; set; }

		[JsonProperty("agentName")]
		public string AgentName { get; set; }

		[JsonProperty("extraInfo")]
		public string ExtraInfo { get; set; }

		[JsonProperty("isSubscribedToEmails", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool? IsSubscribedToEmails { get; set; }

		[JsonProperty("unsubscribedFrom", DefaultValueHandling = DefaultValueHandling.Include)]
		public IEnumerable<string> UnsubscribedFrom { get; set; }

		[JsonProperty("consultant")]
		public string Consultant { get; set; }

		[JsonProperty("idAppUserConsultant")]
		public int IdAppUserConsultant { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("additionalInfo")]
		public string AdditionalInfo { get; set; }

		[JsonProperty("website")]
		public string Website { get; set; }

		[JsonProperty("officeLocation")]
		public string OfficeLocation { get; set; }

		[JsonProperty("idCompany")]
		public int? IdCompany { get; set; }

		[JsonProperty("purchaseType")]
		public string PurchaseType { get; set; }

		[JsonProperty("date")]
		public DateContainerESInfo Date { get; set; }

		[JsonProperty("lead")]
		public LeadContainerESInfo Lead { get; set; }

		[JsonProperty("contactStatus")]
		public string ContactStatus { get; set; }

		[JsonProperty("types")]
		public IEnumerable<string> Types { get; set; }

		[JsonProperty("tags")]
		public IEnumerable<string> Tags { get; set; }

		[Nested]
		[JsonProperty("emails")]
		public IEnumerable<EmailESInfo> Emails { get; set; }

		[Nested]
		[JsonProperty("familyMembers")]
		public IEnumerable<FamilyMemberESInfo> FamilyMembers { get; set; }

		[Nested]
		[JsonProperty("phones")]
		public IEnumerable<PhoneESInfo> Phones { get; set; }

		[Nested]
		[JsonProperty("addresses")]
		public IEnumerable<AddressESInfo> Addresses { get; set; }

		[Nested]
		[JsonProperty("preference")]
		public PreferenceContainerESInfo Preference { get; set; }

		[Nested]
		[JsonProperty("secondaryOwners")]
		public IEnumerable<SecondaryOwnerESInfo> SecondaryOwners { get; set; }

		[Nested]
		[JsonProperty("externalSyncInfo")]
		public ExternalSyncESInfo ExternalSyncInfo { get; set; }

		[Nested]
		[JsonProperty("notes")]
		public IEnumerable<ContactNoteESInfo> Notes { get; set; }

		[JsonProperty("isAssignedThroughRouting")]
		public bool IsAssignedThroughRouting { get; set; }

		[JsonProperty("sharedIdAppUsers")]
		public IEnumerable<int> SharedIdAppUsers { get; set; }

		[JsonProperty("unengaged", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool Unengaged { get; set; }
	}
}
