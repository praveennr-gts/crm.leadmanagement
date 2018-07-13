using System.Web.Script.Serialization;

namespace Gabriels.CRM.Common.Serialization
{
	public class JSSerializer : IJSSerializer
	{
		public string Serialize(object obj)
		{
			if (obj == null) return null;
			return new JavaScriptSerializer().Serialize(obj);
		}

		public T Deserialize<T>(string input)
		{
			if (string.IsNullOrEmpty(input)) return default(T);
			return (T)new JavaScriptSerializer().Deserialize(input, typeof(T));
		}
	}
}
