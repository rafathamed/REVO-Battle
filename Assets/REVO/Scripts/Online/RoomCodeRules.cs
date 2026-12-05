using System;
using UnityEngine;
namespace RevoBattle.Online
{
    public static class RoomCodeRules
    {
        public static string Generate(int length = 6)
        {
            length = Mathf.Clamp(length, 4, 8);
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            char[] code = new char[length];
            for (int i = 0; i < length; i++) code[i] = alphabet[UnityEngine.Random.Range(0, alphabet.Length)];
            return new string(code);
        }
        public static bool IsValid(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length < 4 || code.Length > 8) return false;
            foreach (char c in code.ToUpperInvariant()) if (!char.IsLetterOrDigit(c) || c == 'I' || c == 'O' || c == '0' || c == '1') return false;
            return true;
        }
    }
}
