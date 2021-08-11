using Gabriels.CRM.Common.HttpContextInfo;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Gabriels.CRM.Common.ContextDataProvider.SessionContext
{
	public class SessionContextGetter : IContextGetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;
		
		public SessionContextGetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public object GetData(string key)
		{
			byte[] sessionValue = null;

			_httpContextInfoProvider.Current?.Session?.TryGetValue(key, out sessionValue);

			return sessionValue != null ? ByteArrayToObject(sessionValue) : null;
		}

		private object ByteArrayToObject(byte[] arrBytes)
		{
			using (var memStream = new MemoryStream())
			{
				var binForm = new BinaryFormatter();
				memStream.Write(arrBytes, 0, arrBytes.Length);
				memStream.Seek(0, SeekOrigin.Begin);
				var obj = binForm.Deserialize(memStream);
				return obj;
			}
		}
	}
}
