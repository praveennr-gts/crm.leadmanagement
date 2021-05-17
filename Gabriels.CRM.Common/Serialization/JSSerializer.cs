
using Newtonsoft.Json;

namespace Gabriels.CRM.Common.Serialization
{
	public class JSSerializer : IJSSerializer
	{
		public string Serialize(object obj)
		{
			if (obj == null) return null;
			return  JsonConvert.SerializeObject(obj);
		}

		public T Deserialize<T>(string input)
		{
			if (string.IsNullOrEmpty(input)) return default(T);
			return (T)JsonConvert.DeserializeObject(input, typeof(T));
		}
	}
}
