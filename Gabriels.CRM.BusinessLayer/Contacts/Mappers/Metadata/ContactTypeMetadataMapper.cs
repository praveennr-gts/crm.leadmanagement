using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactTypeMetadataMapper : BaseMetadataMapperBase<ContactType>, IContactTypeMetadataMapper
	{
		private readonly IContactsBL _contactsBL;

		public ContactTypeMetadataMapper(IContactsBL contactsBL)
		{
			_contactsBL = contactsBL;
		}

		protected override async Task<IDictionary<int, ContactType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _contactsBL.GetContactTypesAsync()).ToDictionary(item => item.IdContactType, item => item));
		}

		protected override async Task<IDictionary<string, ContactType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _contactsBL.GetContactTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}