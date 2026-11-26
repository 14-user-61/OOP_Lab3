namespace Lab3_Task2 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ведіть Текст ");

            string input = Console.ReadLine();

            Console.WriteLine(" Ведіть число");

            int number = Convert.ToInt32(Console.ReadLine());

            string[] words = input.Split(' ');

            for (int i = number; i < words.Length; i++)
            {
                Console.Write(words[i] + " ");
            }
            Console.WriteLine();
        }
    }
}