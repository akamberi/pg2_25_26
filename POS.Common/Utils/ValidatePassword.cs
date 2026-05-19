using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Utilities
{
    public static partial class Utils
    {
        public static string GetValidEmail(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentNullException("Email nuk mund te jete null ose i zbrazet!");
            var trimmedEmail = value.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                throw new ArgumentOutOfRangeException("Vendos nje email te sakte");
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(value);
                return value;
            }
            catch
            {
                throw new ArgumentOutOfRangeException("Vendos nje email te sakte");
            }
        }

        public static string GetValidPassword(string value)
        {
            if (value.Length < 8)
                throw new ArgumentOutOfRangeException("Password duhet te kete te pakten 8 karaktere!");
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVXYZW";
            bool contains = false;
            foreach (var ch in value)
            {
                if (alphabet.Contains(ch))
                {
                    contains = true;
                    break;
                }
            }
            if (!contains)
                throw new ArgumentOutOfRangeException("Password duhet te kete te pakten 1 germe te madhe!");
            //...per germa te vogla, per numra, per karaktere speciale
            return value;
        }
    }
}
