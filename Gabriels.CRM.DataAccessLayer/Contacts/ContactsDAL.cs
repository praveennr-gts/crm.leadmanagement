using System;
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

		public async Task<ContactInfo> GetContactAsync(int idContact)
		{
			return new ContactInfo();
		}

		public async Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAccountGroup, int idAccount, string idAgent)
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
				});
		}
	}
}
