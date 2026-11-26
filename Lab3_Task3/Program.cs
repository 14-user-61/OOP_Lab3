namespace Lab3_Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" площу якої фігури ти хоче отримати");
            Console.WriteLine(" a Квадрат ");
            Console.WriteLine(" b Круг ");
            Console.WriteLine(" c Прямокутник");  
            Console.WriteLine(" d Трикутник ");
            string figure = Console.ReadLine();
            switch (figure)
            {
                case "a":
                    {
                        Console.WriteLine("Введіть сторону квадрата");
                        double side = Convert.ToDouble(Console.ReadLine());
                        double area = side * side;
                        Console.WriteLine($"Площа квадрата {area} ");
                        break;   
                    }
                case "b":
                    {
                        Console.WriteLine("Введіть радіус кола");
                        double radius = Convert.ToDouble(Console.ReadLine());
                        double area = Math.PI * radius * radius;
                        Console.WriteLine($"Площа круга {area}");
                        break;
                    }
                case "c":
                    {
                        Console.WriteLine("Введіть розмір двох сторін прямокутника");
                        double Size1 = Convert.ToDouble(Console.ReadLine ());
                        double Size2 = Convert.ToDouble(Console.ReadLine());
                        double area = Size1 * Size2;
                        Console.WriteLine($"Площа прямокутника {area}");
                        break;
                    }
                case "d":
                    {
                        Console.WriteLine("Ведіть розмір основи на висоти трикутник");
                        double size = Convert.ToDouble(Console.ReadLine());
                        double Height = Convert.ToDouble(Console.ReadLine());
                        double area = (size * Height / 2);
                        Console.WriteLine($"Площа трикутника {area}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Ви вели не правильну фігуру");
                        break;

                    }
            }
     
        }
    }
}
