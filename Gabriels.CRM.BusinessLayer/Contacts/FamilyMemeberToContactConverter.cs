using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class FamilyMemeberToContactConverter : BaseBL, IFamilyMemeberToContactConverter
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public FamilyMemeberToContactConverter(IContactsDAL contactsDAL, IMetadataMapperFactory metadataMapperFactory)
		{
			_contactsDAL = contactsDAL;
			_metadataMapperFactory = metadataMapperFactory;
		}

		public async Task<ContactFamilyMember> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, int idContact, string firstName, string lastName,
			string email, IEnumerable<ContactType> contactTypes)
		{
			var contactFamilyMemberInfo =
				await
					_contactsDAL.ConvertContactFamilyMemberToContactAsync(idContactFamilyMember, firstName, lastName, email,
						Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));

			if (contactFamilyMemberInfo.IdContactConverted == null)
				return null;

			var contactsESInfo = await _contactsDAL.SearchContactsByIdsAsync(new List<int> { idContact }, 0, null);
			if (contactsESInfo.Item2 == 0)
				return null;

			var contactESInfo = contactsESInfo.Item1.First();

			if (contactESInfo.IdAccountGroup > 0)
			{
				var contactFamilyMemberESInfo = new ContactESInfo
				{
					Id = (int)contactFamilyMemberInfo.IdContactConverted,
					IdAgent = contactESInfo.IdAgent,
					IdAccount = contactESInfo.IdAccount,
					IdAccountGroup = contactESInfo.IdAccountGroup,
					Tags = contactESInfo.Tags,
					Account = contactESInfo.Account,
					Date = new DateContainerESInfo { DateCreated = DateTime.Now },
					FirstName = firstName,
					LastName = lastName,
					Emails = new List<EmailESInfo> { new EmailESInfo { Email = email, IsPrimary = true, IsVerified = false } },
					Types = await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactTypes.Select(ct => ct.IdContactType))
				};

				await _contactsDAL.IndexAsync(contactFamilyMemberESInfo);
			}

			return Mapper.Map<ContactFamilyMember>(contactFamilyMemberInfo);
		}
	}
}
