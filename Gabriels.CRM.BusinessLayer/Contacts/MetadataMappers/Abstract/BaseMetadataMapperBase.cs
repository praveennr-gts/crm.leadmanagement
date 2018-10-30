using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Contacts.MetadataMappers.Abstract
{
	public abstract class BaseMetadataMapperBase<T> : IMetadataMapper<T> where T : class, IKey
	{
		protected IDictionary<int, T> IdDictionary;
		protected IDictionary<string, T> KeyDictionary;

		protected abstract Task<IDictionary<int, T>> GetIdDictionary();

		protected abstract Task<IDictionary<string, T>> GetKeyDictionary();

		public string GetMetadataKeyById(int id)
		{
			return GetMetadataKeysByIds(new[] { id }).FirstOrDefault();
		}

		public IEnumerable<string> GetMetadataKeysByIds(IEnumerable<int> ids)
		{
			var result = new List<string>();

			foreach (var id in ids)
			{
				if (IdDictionary.ContainsKey(id))
				{
					result.Add(IdDictionary[id].Key);
				}
			}

			return result;
		}

		public T GetRecordByMetadataKey(string key)
		{
			return GetRecordsByMetadataKeys(new[] { key }).FirstOrDefault();
		}

		public IEnumerable<T> GetRecordsByMetadataKeys(IEnumerable<string> keys)
		{
			var result = new List<T>();

			foreach (var key in keys)
			{
				if (KeyDictionary.ContainsKey(key))
				{
					result.Add(KeyDictionary[key]);
				}
			}

			return result;
		}
	}
}