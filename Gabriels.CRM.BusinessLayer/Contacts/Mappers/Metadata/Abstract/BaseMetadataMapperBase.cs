using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract
{
	public abstract class BaseMetadataMapperBase<T> : IMetadataMapper<T> where T : class, IKey
	{
		protected IDictionary<int, T> IdDictionary;
		protected IDictionary<string, T> KeyDictionary;

		protected abstract Task<IDictionary<int, T>> GetIdDictionary();

		protected abstract Task<IDictionary<string, T>> GetKeyDictionary();

		public async Task<string> GetMetadataKeyByIdAsync(int id)
		{
			return  (await GetMetadataKeysByIdsAsync(new[] { id })).FirstOrDefault();
		}

		public async Task<IEnumerable<string>> GetMetadataKeysByIdsAsync(IEnumerable<int> ids)
		{
			var result = new List<string>();
			var dictionary = await GetIdDictionary();

			foreach (var id in ids)
			{
				if (dictionary.ContainsKey(id))
				{
					result.Add(dictionary[id].Key);
				}
			}

			return result;
		}

		public async Task<T> GetRecordByMetadataKeyAsync(string key)
		{
			return (await GetRecordsByMetadataKeysAsync(new[] { key })).FirstOrDefault();
		}

		public async Task<IEnumerable<T>> GetRecordsByMetadataKeysAsync(IEnumerable<string> keys)
		{
			var result = new List<T>();
			var dictionary = await GetKeyDictionary();

			foreach (var key in keys)
			{
				if (!string.IsNullOrEmpty(key) && dictionary.ContainsKey(key))
				{
					result.Add(dictionary[key]);
				}
			}

			return result;
		}
	}
}