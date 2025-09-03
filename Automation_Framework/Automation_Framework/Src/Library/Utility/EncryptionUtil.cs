using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Automation_Framework.Src.Library.Utility
{
    internal class EncryptionUtil
    {
        public static string EncodeKey(string key)
        {
            byte[] encodedBytes = Encoding.UTF8.GetBytes(key);
            return Convert.ToBase64String(encodedBytes);
        }

        public static string DecodeKey(string keyToDecode)
        {
            byte[] decodedBytes = Convert.FromBase64String(keyToDecode);
            return Encoding.UTF8.GetString(decodedBytes);
        }
        //static void Main()
        //{
        //    string originalKey = "Hello, World!";

        //    // Encode
        //    string encodedKey = EncryptionUtil.EncodeKey(originalKey);
        //    Console.WriteLine("Encoded: " + encodedKey);

        //    // Decode
        //    string decodedKey = EncryptionUtil.DecodeKey(encodedKey);
        //    Console.WriteLine("Decoded: " + decodedKey);
        //}
    }
}
