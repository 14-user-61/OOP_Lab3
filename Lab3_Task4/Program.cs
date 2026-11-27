namespace Lab3_Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ведіть буть який текст");
            string text = Console.ReadLine();
            int position;
            for (int i = 0; i < text.Length; i++)
            {
                position = i + 1;
                if (position % 3 == 0 && position % 5 == 0)
                {
                    Console.Write("?");
                }
                else if (position % 3 == 0)
                {
                    Console.Write("X");
                }
                else if (position % 5 == 0)
                {
                    Console.Write("9");
                }
                else
                {
                    Console.Write(text[i]);
                }
            }


        }
    }
}

      

   
