namespace Gabriels.CRM.BusinessLayer.Security
{
	public interface IEncryptor
	{
		string EncryptString(string PlainText);
	}
}