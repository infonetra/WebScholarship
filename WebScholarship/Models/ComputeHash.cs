using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace WebScholarship.Models
{
    public class ComputeHash
    {
        public string ComputeSha256Hash(string input)
        {
            // Convert the input string to a byte array
            byte[] bytes = Encoding.UTF8.GetBytes(input);

            // Create an instance of SHA256
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Convert the byte array to a hex string
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // Convert each byte to a hex string
                }

                return sb.ToString();
            }
        }


        public string GeneratePassword(int length, bool includeUppercase = true, bool includeLowercase = true, bool includeDigits = true, bool includeSpecialChars = true)
        {
            const string upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowerCase = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specialChars = "!@#$%^&*()_+[]{}|;:,.<>?";

            string characterSet = "";

            if (includeUppercase)
                characterSet += upperCase;
            if (includeLowercase)
                characterSet += lowerCase;
            if (includeDigits)
                characterSet += digits;
            if (includeSpecialChars)
                characterSet += specialChars;

            if (string.IsNullOrEmpty(characterSet))
                throw new ArgumentException("At least one character set must be selected.");

            Random random = new Random();
            return new string(Enumerable.Repeat(characterSet, length)
                .Select(set => set[random.Next(set.Length)]).ToArray());
        }
    }
}