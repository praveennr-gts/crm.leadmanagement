using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers
{
	public class ChannelMetadataMapper : IChannelMetadataMapper
	{
		public string GetMetadataKeyById(int id)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids)
		{
			throw new System.NotImplementedException();
		}

		public IEnumerable<Channel> GetRecordsByMetadataKeys(IEnumerable<string> keys)
		{
			throw new System.NotImplementedException();
		}
	}
}