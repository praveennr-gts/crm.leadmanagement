using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers
{
	public class ContactPurchaseTypeMetadataMapper : IContactPurchaseTypeMetadataMapper
	{
		public string GetMetadataKeyById(int id)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<ContactPurchaseType> GetRecordsByMetadataKeys(IEnumerable<string> keys)
		{
			throw new System.NotImplementedException();
		}
	}
}