using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.Base;

namespace Gabriels.CRM.BusinessLayer.Serialization
{
	public class XmlSerializerBL : BaseBL, IXmlSerializerBL
	{
		public string Serialize<T>(T obj)
		{
			var serializer = new XmlSerializer(typeof(T));

			using (var stream = new MemoryStream())
			{
				using (var xtWriter = new XmlTextWriter(stream, Encoding.UTF8))
				{
					serializer.Serialize(xtWriter, obj);

					xtWriter.Flush();
					stream.Seek(0, SeekOrigin.Begin);

					using (var reader = new StreamReader(stream, Encoding.UTF8))
					{
						return reader.ReadToEnd();
					}
				}
			}
		}
	}
}
