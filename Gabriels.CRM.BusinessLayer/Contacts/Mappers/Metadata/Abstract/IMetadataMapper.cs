using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract
{
	public interface IMetadataMapper<T> where T: class 
	{
		Task<string> GetMetadataKeyByIdAsync(int id);

		Task<IEnumerable<string>> GetMetadataKeysByIdsAsync(IEnumerable<int> ids);

		Task<T> GetRecordByMetadataKeyAsync(string key);

		Task<IEnumerable<T>> GetRecordsByMetadataKeysAsync(IEnumerable<string> keys);
	}
}
