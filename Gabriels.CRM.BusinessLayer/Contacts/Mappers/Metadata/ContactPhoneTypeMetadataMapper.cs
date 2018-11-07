using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactPhoneTypeMetadataMapper : BaseMetadataMapperBase<ContactPhoneType>, IContactPhoneTypeMetadataMapper
	{
		private readonly IContactsBL _contactsBL;

		public ContactPhoneTypeMetadataMapper(IContactsBL contactsBL)
		{
			_contactsBL = contactsBL;
		}

		protected override async Task<IDictionary<int, ContactPhoneType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _contactsBL.GetContactPhoneTypesAsync()).ToDictionary(item => item.IdPhoneType, item => item));
		}

		protected override async Task<IDictionary<string, ContactPhoneType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _contactsBL.GetContactPhoneTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}