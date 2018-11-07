using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactRelationshipTypeMetadataMapper : BaseMetadataMapperBase<ContactRelationshipType>, IContactRelationshipTypeMetadataMapper
	{
		private readonly IContactsBL _contactsBL;

		public ContactRelationshipTypeMetadataMapper(IContactsBL contactsBL)
		{
			_contactsBL = contactsBL;
		}

		protected override async Task<IDictionary<int, ContactRelationshipType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _contactsBL.GetContactRelationshipTypesAsync()).ToDictionary(item => item.IdContactRelationshipType, item => item));
		}

		protected override async Task<IDictionary<string, ContactRelationshipType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _contactsBL.GetContactRelationshipTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}