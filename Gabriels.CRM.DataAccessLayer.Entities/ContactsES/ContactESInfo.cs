using System.Collections.Generic;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	[JsonObject(Title = "contact")]
	[Nest.ElasticsearchType(IdProperty = "Id", Name = "contact")]
	public class ContactESInfo
	{
		[JsonProperty("id")]
		public int Id { get; set; }
		
		[JsonProperty("idLead")]
		public int IdLead { get; set; }

		[JsonProperty("idParentContact", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int? IdParentContact { get; set; }

		[JsonProperty("idAgent")]
		public string IdAgent { get; set; }

		[JsonProperty("idAccount", DefaultValueHandling = DefaultValueHandling.Include)]
		public int IdAccount { get; set; }

		[JsonProperty("idAccountGroup")]
		public int IdAccountGroup { get; set; }

		[JsonProperty("account")]
		public string Account { get; set; }

		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("agentName")]
		public string AgentName { get; set; }

		[JsonProperty("extraInfo")]
		public string ExtraInfo { get; set; }

		//[JsonProperty("isActive", DefaultValueHandling = DefaultValueHandling.Include)]
		//public bool IsActive { get; set; }

		[JsonProperty("isSubscribedToEmails")]
		public bool IsSubscribedToEmails { get; set; }

		[JsonProperty("unsubscribedFrom")]
		public IEnumerable<string> UnsubscribedFrom { get; set; }
		
		[JsonProperty("consultant")]
		public string Consultant { get; set; }

		[JsonProperty("idAppUserConsultant", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int IdAppUserConsultant { get; set; }

		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("additionalInfo")]
		public string AdditionalInfo { get; set; }

		[JsonProperty("website")]
		public string Website { get; set; }

		[JsonProperty("officeLocation")]
		public string OfficeLocation { get; set; }

		[JsonProperty("companyName")]
		public string CompanyName { get; set; }

		[JsonProperty("purchaseType")]
		public string PurchaseType { get; set; }

		[JsonProperty("date")]
		public DateContainerESInfo Date { get; set; }

		[JsonProperty("externalSyncId")]
		public ExternalSyncESInfo ExternalSyncEsInfo { get; set; }

		[JsonProperty("lead")]
		public LeadContainerESInfo Lead { get; set; }

		[JsonProperty("contactGroup")]
		public string ContactGroup { get; set; }

		[JsonProperty("preference")]
		public PreferenceContainerESInfo Preference { get; set; }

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
	}
}
