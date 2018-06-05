using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	class ContactsDAL : BaseDataAccessLayer, IContactsDAL
	{
		public ContactsDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<ContactInfo> GetContactAsync(int idContact, string authenticationToken)
		{
			var tuple = await QueryMultipleAsync<ContactInfo, ContactTypeInfo, ContactPhoneInfo, ContactEmailInfo, ContactAddressInfo, ContactListingInfo, ContactFamilyMemberInfo, ContactCompanyInfo>("usp_CRM_GetContactById", new { IdContact = idContact, AuthenticationToken = authenticationToken });

			var result = tuple.Item1.FirstOrDefault();
			
			if (result == null) return null;

			result.ContactTypes = tuple.Item2.ToList();
			result.Phones = tuple.Item3.ToList();
			result.Emails = tuple.Item4.ToList();
			result.Addresses = tuple.Item5.ToList();
			result.Listings = tuple.Item6.ToList();
			result.FamilyMembers = tuple.Item7.Item1.ToList();
			result.Company = tuple.Item7.Item2.FirstOrDefault();

			return result;
		}

		public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAccountGroup, int idAccount, string idAgent, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<ContactResultInfo>("usp_CRM_CreateContact",
				new
				{
					contactInfo.IdContactGroup,
					IdAgent = idAgent,
					IdAccountGroup = idAccountGroup,
					contactInfo.Title,
					contactInfo.SubscribedToEmails,
					contactInfo.Name,
					contactInfo.IdParentContact,
					contactInfo.ExtraInfo,
					contactInfo.Tag,
					contactInfo.Consultant,
					contactInfo.Budget,
					contactInfo.Birthday,
					contactInfo.Anniversary, 
					contactInfo.IdPurchaseType,
					contactInfo.PurchaseDate,
					contactInfo.Notes,
					contactInfo.Website,
					contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					contactInfo.Company.CompanyName,
					CompanyEmployeeCount = contactInfo.Company.EmployeeCount,
					ContactPhones = contactInfo.Phones.AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = contactInfo.Emails.AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = contactInfo.Addresses.AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = contactInfo.Listings.AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = contactInfo.FamilyMembers.AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = contactInfo.ContactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					AuthenticationToken = authenticationToken,
					IdLeadStatus = contactInfo.LeadStatus,
					IdLeadType = contactInfo.LeadType,
					LeadFlag = contactInfo.Flag,
					Comments = contactInfo.Comments
				});
		}

		public async Task UpdateContactAsync(ContactInfo contactInfo, int idWebsite, string authenticationToken)
		{
			await ExecuteAsync("usp_CRM_UpdateContact",
				new
				{
					contactInfo.IdContact,
					contactInfo.SubscribedToEmails,
					contactInfo.IdContactGroup,
					contactInfo.Name,
					contactInfo.ExtraInfo,
					contactInfo.Tag,
					contactInfo.Active,
					contactInfo.IdAgent,
					AuthenticationToken = authenticationToken,
					contactInfo.Title,
					contactInfo.Consultant,
					contactInfo.Budget,
					contactInfo.Birthday,
					contactInfo.Anniversary,
					contactInfo.IdPurchaseType,
					contactInfo.PurchaseDate,
					contactInfo.Notes,
					contactInfo.Website,
					contactInfo.OfficeLocation,
					IdWebsite = idWebsite,
					contactInfo.Company.CompanyName,
					CompanyEmployeeCount = contactInfo.Company.EmployeeCount,
					ContactPhones = contactInfo.Phones.AsTableValuedParameter(TVPType.ContactPhone, TVPColumnDefinition.ContactPhone),
					ContactEmails = contactInfo.Emails.AsTableValuedParameter(TVPType.ContactEmail, TVPColumnDefinition.ContactEmail),
					ContactAddresses = contactInfo.Addresses.AsTableValuedParameter(TVPType.ContactAddress, TVPColumnDefinition.ContactAddress),
					ContactListings = contactInfo.Listings.AsTableValuedParameter(TVPType.ContactListing, TVPColumnDefinition.ContactListing),
					ContactFamilyMembers = contactInfo.FamilyMembers.AsTableValuedParameter(TVPType.ContactFamilyMember, TVPColumnDefinition.ContactFamilyMember),
					ContactTypes = contactInfo.ContactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
					IdLead = contactInfo.IdLead,
					IdLeadStatus = contactInfo.LeadStatus,
					IdLeadType = contactInfo.LeadType,
					LeadFlag = contactInfo.Flag,
					Comments = contactInfo.Comments
				});
		}
	}
}
