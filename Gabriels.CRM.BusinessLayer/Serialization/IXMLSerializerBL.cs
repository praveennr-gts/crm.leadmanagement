namespace Gabriels.CRM.BusinessLayer.Serialization
{
	public interface IXmlSerializerBL
	{
		string Serialize<T>(T obj);
	}
}