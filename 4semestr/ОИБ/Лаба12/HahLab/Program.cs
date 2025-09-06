using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static byte[] PadData(byte[] data, int blockSize = 8)
    {
        int paddingLength = blockSize - (data.Length % blockSize);
        byte[] padded = new byte[data.Length + paddingLength];
        Buffer.BlockCopy(data, 0, padded, 0, data.Length);
        for (int i = data.Length; i < padded.Length; i++)
            padded[i] = (byte)paddingLength;
        return padded;
    }

    static byte[] UnpadData(byte[] data)
    {
        int paddingLength = data[data.Length - 1];
        byte[] unpadded = new byte[data.Length - paddingLength];
        Buffer.BlockCopy(data, 0, unpadded, 0, unpadded.Length);
        return unpadded;
    }

    static void EncryptDecrypt()
    {
        string surname = "Шмат";
        byte[] data = Encoding.UTF8.GetBytes(surname);

        using (TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider())
        {
            tripleDES.KeySize = 128;
            tripleDES.GenerateKey();
            tripleDES.GenerateIV();
            tripleDES.Mode = CipherMode.CBC;
            tripleDES.Padding = PaddingMode.None;

            byte[] paddedData = PadData(data, 8);

            ICryptoTransform encryptor = tripleDES.CreateEncryptor();
            byte[] encrypted = encryptor.TransformFinalBlock(paddedData, 0, paddedData.Length);

            ICryptoTransform decryptor = tripleDES.CreateDecryptor();
            byte[] decryptedPadded = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
            byte[] decrypted = UnpadData(decryptedPadded);
            string decryptedText = Encoding.UTF8.GetString(decrypted);

            Console.WriteLine($"Исходная фамилия: {surname}");
            Console.WriteLine($"Ключ (hex): {BitConverter.ToString(tripleDES.Key).Replace("-", "")}");
            Console.WriteLine($"IV (hex): {BitConverter.ToString(tripleDES.IV).Replace("-", "")}");
            Console.WriteLine($"Зашифрованные данные (hex): {BitConverter.ToString(encrypted).Replace("-", "")}");
            Console.WriteLine($"Расшифрованная фамилия: {decryptedText}");

            File.WriteAllBytes("key.bin", tripleDES.Key);
            File.WriteAllBytes("iv.bin", tripleDES.IV);
            File.WriteAllBytes("encrypted.bin", encrypted);
        }
    }

    static void Hash()
    {
        string surname = "Шмат";
        byte[] data = Encoding.UTF8.GetBytes(surname);

        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(data);
            string hashHex = BitConverter.ToString(hash).Replace("-", "").ToLower();

            Console.WriteLine($"\nХеш SHA-384 фамилии '{surname}':");
            Console.WriteLine(hashHex);

            File.WriteAllBytes("hash.bin", hash);
        }
    }

    static void VerifySignature()
    {
        string originalMessage = "Шмат";
        string fakeMessage = "Шамт";

        using (MD5 md5 = MD5.Create())
        {
            byte[] originalHash = md5.ComputeHash(Encoding.UTF8.GetBytes(originalMessage));
            string originalHashHex = BitConverter.ToString(originalHash).Replace("-", "").ToLower();

            byte[] fakeHash = md5.ComputeHash(Encoding.UTF8.GetBytes(fakeMessage));
            string fakeHashHex = BitConverter.ToString(fakeHash).Replace("-", "").ToLower();

            Console.WriteLine($"\nПроверка подписи (оригинал): {originalHashHex}");
            Console.WriteLine($"Проверка подписи (подделка): {fakeHashHex} {(fakeHashHex == originalHashHex ? "OK" : "FAIL")}");
        }
    }

    static void Main(string[] args)
    {
        EncryptDecrypt();
        Hash();
        VerifySignature();
    }
}
