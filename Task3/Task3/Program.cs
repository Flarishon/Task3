using static System.Net.Mime.MediaTypeNames;

namespace Task3
{
    public class Logic
    {
        public static string percenageOfLetters(string text)
        {
            int letterCount = 0;
            double percentage;
            string result = "";

            foreach (char symbol in text)
            {
                if (char.IsLetter(symbol))
                {
                    letterCount++;
                }
            }

            percentage = Math.Round((double)letterCount / text.Length * 100, 2);

            result = "Доля букв: " + percentage + "%";

            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "";

            try
            {
                text = Console.ReadLine();

                if (string.IsNullOrEmpty(text))
                {
                    throw new ArgumentNullException("", "Строка пуста.\n");
                }
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
            }

            string result = Logic.percenageOfLetters(text);

            Console.WriteLine(result);
        }
    }
}
