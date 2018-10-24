using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract
{
	public interface IMetadataMapper<out T> where T: class 
	{
		string GetMetadataKeyById(int id);

		IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids);

		IEnumerable<T> GetRecordsByMetadataKeys(IEnumerable<string> keys);
	}
}
