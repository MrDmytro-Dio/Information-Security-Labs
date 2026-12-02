using System.IO;
using System.Security.Cryptography;

namespace Lab5_1_Symmetric
{
    internal class SymmetricCipher
    {
        public byte[] Encrypt(SymmetricAlgorithm algorithm, byte[] dataToEncrypt, byte[] key, byte[] iv)
        {
            algorithm.Key = key;
            algorithm.IV = iv;

            ICryptoTransform encryptor = algorithm.CreateEncryptor(algorithm.Key, algorithm.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    csEncrypt.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                    csEncrypt.FlushFinalBlock();
                    return msEncrypt.ToArray();
                }
            }
        }

        public byte[] Decrypt(SymmetricAlgorithm algorithm, byte[] dataToDecrypt, byte[] key, byte[] iv)
        {
            algorithm.Key = key;
            algorithm.IV = iv;

            ICryptoTransform decryptor = algorithm.CreateDecryptor(algorithm.Key, algorithm.IV);

            using (MemoryStream msDecrypt = new MemoryStream(dataToDecrypt))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (MemoryStream msPlain = new MemoryStream())
                    {
                        csDecrypt.CopyTo(msPlain);
                        return msPlain.ToArray();
                    }
                }
            }
        }
    }
}