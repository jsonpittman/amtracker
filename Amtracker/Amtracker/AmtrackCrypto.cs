namespace Amtracker
{

    using System;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;

    public static class AmtrakCrypto
    {
        // Defaults that match the repo at the time of writing.
        // If you’re already pulling these at runtime, pass them into Parse(...) instead.
        private const int MasterSegment = 88; // length of the trailing “private key” segment
        private const int Pbkdf2Iterations = 1000; // CryptoJS PBKDF2 iterations
        private const int KeySizeBytes = 16;       // CryptoJS keySize=4 "words" => 16 bytes (AES-128)

        /// <summary>
        /// Decrypts a base64-encoded ciphertext using a password-derived key (PBKDF2-SHA1) and AES-CBC/PKCS7.
        /// This mirrors:
        ///   CryptoJS.AES.decrypt(CipherParams(Base64(content)), PBKDF2(password, Hex.parse(s), {keySize:4, iterations:1e3}), {iv: Hex.parse(iv)})
        /// </summary>
        public static string Decrypt(string contentBase64, string password, string saltHex, string ivHex)
        {
            if (contentBase64 == null) throw new ArgumentNullException(nameof(contentBase64));
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (saltHex == null) throw new ArgumentNullException(nameof(saltHex));
            if (ivHex == null) throw new ArgumentNullException(nameof(ivHex));

            byte[] cipherBytes = Convert.FromBase64String(contentBase64);
            byte[] salt = HexToBytes(saltHex);
            byte[] iv = HexToBytes(ivHex);

            // PBKDF2-SHA1, 1000 iterations, 16-byte key (AES-128)
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA1, KeySizeBytes);

            using var aes = Aes.Create();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = key;
            aes.IV = iv;

            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cs.Write(cipherBytes, 0, cipherBytes.Length);
                cs.FlushFinalBlock();
            }

            return Encoding.UTF8.GetString(ms.ToArray());
        }

        /// <summary>
        /// Takes the raw encrypted response string and returns the decrypted JSON string.
        /// Equivalent to the JS:
        ///   const contentHash = data.slice(0, data.length - masterSegment);
        ///   const privateKey = decrypt(data.slice(data.length - masterSegment), publicKey).split('|')[0];
        ///   const json = decrypt(contentHash, privateKey);
        /// </summary>
        public static string Parse(string encryptedBlob, string publicKey, string saltHex, string ivHex, int masterSegment = MasterSegment)
        {
            if (encryptedBlob == null) throw new ArgumentNullException(nameof(encryptedBlob));
            if (publicKey == null) throw new ArgumentNullException(nameof(publicKey));

            int contentLen = encryptedBlob.Length - masterSegment;
            if (contentLen <= 0) throw new ArgumentException("Encrypted blob is shorter than master segment.");

            string contentHashBase64 = encryptedBlob.Substring(0, contentLen);
            string privateKeyHashBase64 = encryptedBlob.Substring(contentLen, masterSegment);

            // Step 1: decrypt trailing segment with public key → "privateKey|timestamp"
            string privateKeyAndTs = Decrypt(privateKeyHashBase64, publicKey, saltHex, ivHex);
            string privateKey = privateKeyAndTs.Split('|')[0];

            // Step 2: decrypt main content with derived key from private key
            string json = Decrypt(contentHashBase64, privateKey, saltHex, ivHex);
            return json; // Typically you’ll JSON-deserialize this afterward
        }

        private static byte[] HexToBytes(string hex)
        {
            if (hex.Length % 2 != 0) throw new ArgumentException("Hex string must have an even length.", nameof(hex));
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }


}