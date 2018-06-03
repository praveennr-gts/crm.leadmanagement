using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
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

		public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<Contact> GetContactAsync(int idContact)
		{
			var contactInfo = await _contactsDAL.GetContactAsync(idContact);

			return Mapper.Map<Contact>(contactInfo);
		}
		
		public async Task<ContactResult> CreateContactAsync(Contact contact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			string idAgent = user.RecordType == RecordType.Agent ? user.IdAgent : contact.IdAgent;
			if (idAgent == "0")  idAgent = null;

			contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
			contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
			contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();

			var contactInfo = Mapper.Map<ContactInfo>(contact);

			var result = await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAccountGroup, user.IdAccount, idAgent);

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
	}
}
