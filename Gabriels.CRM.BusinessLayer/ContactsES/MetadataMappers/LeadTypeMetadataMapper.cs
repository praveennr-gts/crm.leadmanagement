using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract
{
	public class LeadTypeMetadataMapper : ILeadTypeMetadataMapper
	{
		public string GetMetadataKeyById(int id)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<LeadType> GetRecordsByMetadataKeys(IEnumerable<string> keys)
		{
			throw new System.NotImplementedException();
		}
	}
}