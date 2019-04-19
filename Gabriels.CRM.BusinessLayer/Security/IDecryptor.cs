namespace Gabriels.CRM.BusinessLayer.Security
{
	public interface IDecryptor
	{
		string DecryptString(string CipherText);
	}
}