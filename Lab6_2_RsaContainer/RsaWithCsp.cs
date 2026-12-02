using System.Security.Cryptography;

namespace Lab6_2_RsaContainer
{
    internal class RsaWithCsp
    {
        private static readonly string CspContainerName = "RsaContainerLab6";

        public static void AssignNewKey()
        {
            CspParameters cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;
            }
        }

        public static byte[] EncryptData(byte[] dataToEncrypt)
        {
            CspParameters cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;
                return rsa.Encrypt(dataToEncrypt, true);
            }
        }

        public static byte[] DecryptData(byte[] dataToDecrypt)
        {
            CspParameters cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName
            };

            using (var rsa = new RSACryptoServiceProvider(2048, cspParams))
            {
                rsa.PersistKeyInCsp = true;
                return rsa.Decrypt(dataToDecrypt, true);
            }
        }

        public static void DeleteKeyInCsp()
        {
            CspParameters cspParams = new CspParameters
            {
                KeyContainerName = CspContainerName
            };

            using (var rsa = new RSACryptoServiceProvider(cspParams))
            {
                rsa.PersistKeyInCsp = false;
                rsa.Clear();
            }
        }
    }
}