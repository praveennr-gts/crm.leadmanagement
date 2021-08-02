using Gabriels.CRM.BusinessLayer.Base;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Gabriels.CRM.BusinessLayer.Security
{
	public class Decryptor : BaseBL, IDecryptor
	{
        // This size of the IV (in bytes) must = (keysize / 8).  Default keysize is 256, so the IV must be
        // 32 bytes long.  Using a 16 character string here gives us 32 bytes when converted to a byte array.
        private const string InitVector = "s1p3e5n7c9e11r13";
        // This constant is used to determine the keysize of the encryption algorithm
        private const int Keysize = 256;
                
        //Decrypt
        public string DecryptString(string CipherText)
        {
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(InitVector);
            byte[] cipherTextBytes = HttpServerUtility.UrlTokenDecode(CipherText);
            PasswordDeriveBytes password = new PasswordDeriveBytes("littlelukebigjoe", null);
            byte[] keyBytes = password.GetBytes(Keysize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged {Mode = CipherMode.CBC};
            //symmetricKey.Padding = PaddingMode.None;
            ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream(cipherTextBytes);
            CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
            byte[] plainTextBytes = new byte[cipherTextBytes.Length];
            int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
            memoryStream.Close();
            cryptoStream.Close();
            return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
        }
    }
}



