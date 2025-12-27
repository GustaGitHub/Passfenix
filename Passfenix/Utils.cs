using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Passfenix
{
    public class Utils
    {
        public static string GeneratePassword(char[] alpha, char[] numbers, char[] specialChars, int passwordSize)
        {
            StringBuilder password = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < passwordSize; i++)
            {
                char[] charArraySelected = random.Next(0, 10) % 2 == 0 ? alpha : numbers;
                bool charToLower = random.Next(0, 16) % 2 == 0;
                int indexCharSelected = random.Next(0, charArraySelected.Length - 1);
                string charSelected = charArraySelected[indexCharSelected].ToString();
                if (charToLower) charSelected = charSelected.ToUpper();
                password.Append(charSelected);
            }

            int indexSpecialCharRandom = random.Next(0, specialChars.Length - 1);
            int indexPasswordForSpecialChar = random.Next(0, password.Length - 1);
            password[indexPasswordForSpecialChar] = specialChars[indexSpecialCharRandom];

            return password.ToString();
        }
    }
}
