using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRegistry.Application.Validators.Shared
{
    public class Constraints
    {
        public static bool BeNumeric(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            return value.All(char.IsDigit);
        }

        public static bool LetterCheck(string s)
        {
            if (string.IsNullOrEmpty(s) || s == "string")
            {
                return false;
            }

            return s.All(c => IsGeorgian(c) || IsEnglish(c) || char.IsPunctuation(c) || char.IsWhiteSpace(c) || char.IsDigit(c));
        }

        public static bool IsGeorgian(char c)
        {
            return c >= '\u10A0' && c <= '\u10FF';
        }

        public static bool IsEnglish(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
        }

        public static bool CheckAge(DateTime birthDate)
        {
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
            {
                age = age - 1;
            }

            return age > 18;
        }

        public static bool CheckAge(DateTime? birthDate)
        {
            if (!birthDate.HasValue)
            {
                return true;
            }



            return CheckAge(birthDate.Value);
        }
    }
}
