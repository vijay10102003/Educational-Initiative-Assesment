using System;
using System.Globalization;

namespace AstronautSchedule.Utils
{
    public static class InputHelper
    {
        private static readonly string[] AcceptedFormats = new[]
        {
            "yyyy-MM-dd HH:mm",
            "yyyy-M-d H:mm",
            "yyyy-MM-dd H:mm",
            "H:mm",
            "HH:mm"
        };

        public static DateTime ReadDateTime(string prompt)
        {
            Console.Write(prompt);
            while (true)
            {
                var input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    Console.Write("Invalid input. Try again: ");
                    continue;
                }

                if (DateTime.TryParseExact(input, AcceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    if (input.Length <= 5 && input.Contains(":"))
                    {
                        result = DateTime.Today.Add(result.TimeOfDay);
                    }
                    return result;
                }

                if (DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result))
                {
                    return result;
                }

                Console.Write("Invalid input. Expected 'yyyy-MM-dd HH:mm' or 'HH:mm'. Try again: ");
            }
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            Console.Write(prompt);
            while (true)
            {
                var input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int result) && result >= min && result <= max)
                {
                    return result;
                }

                if (min != int.MinValue || max != int.MaxValue)
                    Console.Write($"Invalid input. Enter a number between {min} and {max}: ");
                else
                    Console.Write("Invalid input. Try again: ");
            }
        }
    }
}
