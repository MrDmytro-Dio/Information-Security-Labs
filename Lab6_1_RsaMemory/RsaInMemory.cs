using System.Security.Cryptography;

namespace Lab6_1_RsaMemory
{
    internal class RsaInMemory
    {
        private static RSAParameters _publicKey;
        private static RSAParameters _privateKey;

        public static void AssignNewKey()
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                _publicKey = rsa.ExportParameters(false);
                _privateKey = rsa.ExportParameters(true);
            }
        }

        public static byte[] EncryptData(byte[] dataToEncrypt)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(_publicKey);
                return rsa.Encrypt(dataToEncrypt, true);
            }
        }

        public static byte[] DecryptData(byte[] dataToDecrypt)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsa.ImportParameters(_privateKey);
                return rsa.Decrypt(dataToDecrypt, true);
            }
        }
    }
}