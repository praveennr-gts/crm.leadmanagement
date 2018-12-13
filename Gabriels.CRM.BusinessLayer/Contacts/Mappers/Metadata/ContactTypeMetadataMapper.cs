using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactTypeMetadataMapper : BaseMetadataMapperBase<ContactType>, IContactTypeMetadataMapper
	{
		public IContactsBL ContactsBL { get; set; }

		protected override async Task<IDictionary<int, ContactType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await ContactsBL.GetContactTypesAsync()).ToDictionary(item => item.IdContactType, item => item));
		}

		protected override async Task<IDictionary<string, ContactType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await ContactsBL.GetContactTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}