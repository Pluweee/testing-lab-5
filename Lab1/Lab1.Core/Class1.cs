using System;

namespace Lab1.Core
{
    public static class Lab1Functions
    {
        public static int[] SortArray(int[] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array), "Массив не может быть null.");

            int[] result = (int[])array.Clone();
            for (int i = 0; i < result.Length - 1; i++)
            {
                for (int j = 0; j < result.Length - 1 - i; j++)
                {
                    if (result[j] > result[j + 1])
                    {
                        int temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }
            return result;
        }

        public static bool IsPalindrome(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Строка не может быть null.");

            string cleaned = input.ToLower().Replace(" ", "");
            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }

        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал не определён для отрицательных чисел.", nameof(n));
            if (n > 20)
                throw new ArgumentOutOfRangeException(nameof(n), "Значение слишком велико для типа long.");

            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        public static long Fibonacci(int position)
        {
            if (position < 0)
                throw new ArgumentException("Позиция не может быть отрицательной.", nameof(position));
            if (position > 92)
                throw new ArgumentOutOfRangeException(nameof(position), "Значение слишком велико для типа long.");

            if (position == 0) return 0;
            if (position == 1) return 1;

            long a = 0, b = 1;
            for (int i = 2; i <= position; i++)
            {
                long temp = a + b;
                a = b;
                b = temp;
            }
            return b;
        }

        public static int FindSubstring(string text, string substring)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));
            if (substring == null)
                throw new ArgumentNullException(nameof(substring));

            if (substring.Length == 0) return 0;
            if (substring.Length > text.Length) return -1;

            for (int i = 0; i <= text.Length - substring.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < substring.Length; j++)
                {
                    if (text[i + j] != substring[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found) return i;
            }
            return -1;
        }

        public static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        public static int ReverseInteger(int x)
        {
            long result = 0;
            int sign = x < 0 ? -1 : 1;
            long absX = Math.Abs((long)x);

            while (absX > 0)
            {
                result = result * 10 + absX % 10;
                absX /= 10;
            }

            result *= sign;

            if (result > int.MaxValue || result < int.MinValue)
                return 0;

            return (int)result;
        }

        public static string ToRoman(int number)
        {
            if (number < 1 || number > 3999)
                throw new ArgumentOutOfRangeException(nameof(number),
                    "Число должно быть в диапазоне от 1 до 3999.");

            int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] symbols = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                while (number >= values[i])
                {
                    sb.Append(symbols[i]);
                    number -= values[i];
                }
            }
            return sb.ToString();
        }
    }
}