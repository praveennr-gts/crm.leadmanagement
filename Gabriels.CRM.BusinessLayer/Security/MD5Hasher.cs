using System.Security.Cryptography;
using System.Text;
using Gabriels.CRM.BusinessLayer.Base;

namespace Gabriels.CRM.BusinessLayer.Security
{
	public class MD5Hasher : BaseBL, IMD5Hasher
	{
		public string GetHash(string input)
		{
			var md5Hasher = MD5.Create();

			var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));

			var sBuilder = new StringBuilder();

			foreach (byte t in data)
			{
				sBuilder.Append(t.ToString("x2"));
			}

			return sBuilder.ToString();
		}
	}
}
