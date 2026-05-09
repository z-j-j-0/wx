namespace Zlink.Extensions
{
    public class AesEncrypt
    {
        public static string Encrypt(byte[] toEncrypt, string key, Encoding encoding = null, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;
            byte[] bytes = encoding.GetBytes(key);
            return Encrypt(toEncrypt, bytes, cipherMode, paddingMode, iv);
        }

        public static string Encrypt(byte[] toEncrypt, byte[] key, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            Aes aes = Aes.Create();
            aes.KeySize = 128;
            aes.Key = key;
            if (cipherMode == CipherMode.CBC)
            {
                aes.IV = iv ?? key.Reverse().ToArray();
            }

            aes.Mode = cipherMode;
            aes.Padding = paddingMode;
            return BitConverter.ToString(aes.CreateEncryptor().TransformFinalBlock(toEncrypt, 0, toEncrypt.Length)).Replace("-", "");
        }

        public static string Encrypt(string toEncrypt, string key, Encoding encoding = null, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;
            return Encrypt(encoding.GetBytes(toEncrypt), encoding.GetBytes(key), cipherMode, paddingMode, iv);
        }

        public static string Decrypt(byte[] toDecrypt, string key, Encoding encoding = null, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;
            byte[] bytes = encoding.GetBytes(key);
            return Decrypt(toDecrypt, bytes, encoding, cipherMode, paddingMode, iv);
        }

        public static string Decrypt(byte[] toDecrypt, byte[] key, Encoding encoding = null, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;
            Aes aes = Aes.Create();
            aes.KeySize = 128;
            aes.Key = key;
            if (cipherMode == CipherMode.CBC)
                aes.IV = iv ?? key.Reverse().ToArray();
            aes.Mode = cipherMode;
            aes.Padding = paddingMode;
            byte[] numArray = aes.CreateDecryptor().TransformFinalBlock(toDecrypt, 0, toDecrypt.Length);
            return encoding.GetString(numArray);
        }

        public static string Decrypt(string toDecryptStr, string key, Encoding encoding = null, CipherMode cipherMode = CipherMode.CBC, PaddingMode paddingMode = PaddingMode.PKCS7, byte[] iv = null)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;
            byte[] bytes = encoding.GetBytes(key);
            toDecryptStr = toDecryptStr.Replace(" ", "");
            return Decrypt(toDecryptStr.strToToHexByte(), bytes, encoding, cipherMode, paddingMode, iv);
        }
    }
}
