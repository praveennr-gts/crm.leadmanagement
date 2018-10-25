using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Contacts.MetadataMappers.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.MetadataMappers
{
	public class ContactPurchaseTypeMetadataMapper : IContactPurchaseTypeMetadataMapper
	{
		public string GetMetadataKeyById(int id)
		{
			return "tbd";
		}

		public IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids)
		{
			return new List<string> { "tbd" };
		}

		public IEnumerable<ContactPurchaseType> GetRecordsByMetadataKeys(IEnumerable<string> keys)
		{
			throw new System.NotImplementedException();
		}
	}
}