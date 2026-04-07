using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomPasswordAvalonia.Models
{
    internal class PasswordGenerator
    {
        private static readonly Random _rng = new();

        public string Generate(int length, bool upper, bool lower,
                              bool digits, bool special)
        {
            string pool = "";
            if (upper) pool += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            if (lower) pool += "abcdefghijklmnopqrstuvwxyz";
            if (digits) pool += "0123456789";
            if (special) pool += "!@#$%^&*()-_=+[]{};:,.<>?";

            if (string.IsNullOrEmpty(pool))
                throw new InvalidOperationException("Выберите хотя бы один набор символов");

            return new string(Enumerable.Range(0, length)
                .Select(_ => pool[_rng.Next(pool.Length)])
                .ToArray());
        }
    }
}
