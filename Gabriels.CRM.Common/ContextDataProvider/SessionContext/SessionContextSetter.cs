using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.SessionContext
{
	public class SessionContextSetter : IContextSetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public SessionContextSetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool SetData(string key, object value)
		{
			if (_httpContextInfoProvider.Current?.Session == null) return false;

			_httpContextInfoProvider.Current.Session.Set(key, ObjectToByteArray(value));
			
			return true;
		}

		private byte[] ObjectToByteArray(object obj)
		{
			BinaryFormatter bf = new BinaryFormatter();
			using (var ms = new MemoryStream())
			{
				bf.Serialize(ms, obj);
				return ms.ToArray();
			}
		}
	}
}
