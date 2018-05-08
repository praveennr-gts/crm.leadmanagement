using System.IO;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.Base;

namespace Gabriels.CRM.BusinessLayer.Serialization
{
	public class XmlSerializerBL : BaseBL, IXmlSerializerBL
	{
		public string Serialize<T>(T obj)
		{
			var serializer = new XmlSerializer(typeof(T));
			using (var sw = new StringWriter())
			{
				serializer.Serialize(sw, obj);

				return sw.ToString();
			}
		}
	}
}
