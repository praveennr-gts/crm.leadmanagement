using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactRelationshipTypeMetadataMapper : BaseMetadataMapperBase<ContactRelationshipType>, IContactRelationshipTypeMetadataMapper
	{
		public IContactsBL ContactsBL { get; set; }

		protected override async Task<IDictionary<int, ContactRelationshipType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await ContactsBL.GetContactRelationshipTypesAsync()).ToDictionary(item => item.IdContactRelationshipType, item => item));
		}

		protected override async Task<IDictionary<string, ContactRelationshipType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await ContactsBL.GetContactRelationshipTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}