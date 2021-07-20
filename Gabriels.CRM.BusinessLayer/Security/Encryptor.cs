using Gabriels.CRM.BusinessLayer.Base;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Gabriels.CRM.BusinessLayer.Security
{
	public class Encryptor : BaseBL, IEncryptor
	{
        // This size of the IV (in bytes) must = (keysize / 8).  Default keysize is 256, so the IV must be
        // 32 bytes long.  Using a 16 character string here gives us 32 bytes when converted to a byte array.
        private const string InitVector = "s1p3e5n7c9e11r13";
        // This constant is used to determine the keysize of the encryption algorithm
        private const int Keysize = 256;
        //Encrypt
        public string EncryptString(string PlainText)
        {
            byte[] initVectorBytes = Encoding.UTF8.GetBytes(InitVector);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(PlainText);
            PasswordDeriveBytes password = new PasswordDeriveBytes("littlelukebigjoe", null);
            byte[] keyBytes = password.GetBytes(Keysize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            //symmetricKey.Padding = PaddingMode.None;
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            return HttpServerUtility.UrlTokenEncode(cipherTextBytes);
        }
    }
}



