using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactsBL : BaseBL, IContactsBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
		}

		public async Task<Contact> GetContactByIdContactAsync(int idContact)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, user.Token);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<Contact> GetContactByIdLeadAsync(int idLead)
		{
			return await GetContact(async () =>
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, user.Token);

				return Mapper.Map<Contact>(contactInfo);
			});
		}

		public async Task<ContactResult> CreateContactAsync(Contact contact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			string idAgent = user.RecordType == RecordType.Agent ? user.IdAgent : contact.IdAgent;
			if (idAgent == "0") idAgent = null;

			contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
			contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
			contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			var result = await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAccountGroup, user.IdAccount, idAgent, user.Token);

			return Mapper.Map<ContactResult>(result);
		}

		public async Task UpdateContactAsync(Contact contact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
			contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
			contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			await _contactsDAL.UpdateContactAsync(contactInfo, user.Website.IdWebsite, user.Token);
		}

		public async Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactFamilyMembersByIdContactAsync(idContact);

			return Mapper.Map<IEnumerable<ContactFamilyMember>>(result);
		}

		public async Task AddContactNoteAsync(ContactNote contactNote)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _contactsDAL.AddContactNoteAsync(user.IdAppUser, Mapper.Map<ContactNoteInfo>(contactNote));
		}

		public async Task UpdateContactNoteAsync(ContactNote contactNote)
		{
			await _contactsDAL.UpdateContactNoteAsync(Mapper.Map<ContactNoteInfo>(contactNote));
		}

		public async Task DeleteContactNoteAsync(int idContactNote)
		{
			await _contactsDAL.DeleteContactNoteAsync(idContactNote);
		}

		public async Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0, int? recordsTo = null)
		{
			var result = await _contactsDAL.GetContactNotesAsync(idContact, recordsFrom, recordsTo);

			return new Tuple<IEnumerable<ContactNote>, int>(Mapper.Map<IEnumerable<ContactNote>>(result.Item1), result.Item2);
		}

		public async Task<IEnumerable<Contact>> GetContactsWithFilterAsync(string idAgent = null, string idContacts = null, int? idContactGroup = null,
																		 string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name",
																		 bool orderAscending = true, bool? includeCompanyDetails = null, string contactType = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled(user.Configuration, "enableAgentContactGroup");

			var result = await _contactsDAL.GetContactsWithFilterAsync(enableAgentContactGroup, user.IdAccountGroup, user.IdAccount, !string.IsNullOrEmpty(user.IdAgent) ? user.IdAgent : idAgent, idContacts, idContactGroup, tag, recordsFrom,
																	recordsTo, searchTerm, orderBy, orderAscending, includeCompanyDetails, contactType);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<ContactType>> GetContactTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetContactTypesByIdWebsiteAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<ContactType>>(result);
		}

		public async Task<IEnumerable<ContactType>> GetContactTypesByIdContactAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactTypesByIdContactAsync(idContact);

			return Mapper.Map<IEnumerable<ContactType>>(result);
		}

		public async Task<IEnumerable<Contact>> GetContactsByParentContactIdAsync(int idContact)
		{
			var result = await _contactsDAL.GetContactsByParentContactIdAsync(idContact);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task<IEnumerable<ContactPhoneType>> GetContactPhoneTypesAsync()
		{
			var result = await _contactsDAL.GetContactPhoneTypesAsync();

			return Mapper.Map<IEnumerable<ContactPhoneType>>(result);
		}

		public async Task<IEnumerable<ContactRelationshipType>> GetContactRelationshipTypesAsync()
		{
			var result = await _contactsDAL.GetContactRelationshipTypesAsync();

			return Mapper.Map<IEnumerable<ContactRelationshipType>>(result);
		}

		public async Task<IEnumerable<ContactCompany>> GetContactCompaniesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetContactCompaniesByIdWebsiteAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<ContactCompany>>(result);
		}

		public async Task<IEnumerable<Contact>> GetShowingAgentsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _contactsDAL.GetShowingAgentsAsync(user.IdAccountGroup, user.IdAccount);

			return Mapper.Map<IEnumerable<Contact>>(result);
		}

		public async Task ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name, string email, IEnumerable<ContactType> contactTypes)
		{
			await _contactsDAL.ConvertContactFamilyMemberToContactAsync(idContactFamilyMember, name, email, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));
		}

		private async Task<Contact> GetContact(Func<Task<Contact>> contactProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var contact = await contactProvider();

			if (contact != null)
			{
				contact.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.Anniversary = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.Anniversary, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.PurchaseDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.PurchaseDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
				contact.LastActive = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.LastActive, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

				if (contact.FamilyMembers != null)
				{
					contact.FamilyMembers.ForEach(familyMember =>
					{
						familyMember.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(familyMember.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
					});
				}
			}

			return contact;
		}
	}
}
