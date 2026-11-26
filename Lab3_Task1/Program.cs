namespace Lab3_Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть ціле число ");
            long variableX = Convert.ToInt64(Console.ReadLine());
            long reversed = 0;

            while (variableX != 0)
            {
                long variableY = variableX % 10;
                reversed = reversed * 10 + variableY;
                variableX = variableX / 10;
            }

            Console.WriteLine($"Результат {reversed}");
        }
    }
}
