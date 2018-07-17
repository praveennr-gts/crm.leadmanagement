namespace Gabriels.CRM.Common.Serialization
{
	public interface IJSSerializer
	{
		string Serialize(object obj);
		T Deserialize<T>(string input);
	}
}