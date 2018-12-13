using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactPhoneTypeMetadataMapper : BaseMetadataMapperBase<ContactPhoneType>, IContactPhoneTypeMetadataMapper
	{
		public IContactsBL ContactsBL { get; set; }

		protected override async Task<IDictionary<int, ContactPhoneType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await ContactsBL.GetContactPhoneTypesAsync()).ToDictionary(item => item.IdPhoneType, item => item));
		}

		protected override async Task<IDictionary<string, ContactPhoneType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await ContactsBL.GetContactPhoneTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}