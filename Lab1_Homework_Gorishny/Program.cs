namespace Lab1_Homework_Gorishny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Введите первое число: ");
            int x = int.Parse(Console.ReadLine()); //a = int(input()) 
            Console.WriteLine("Введите второе число: ");
            int y = int.Parse(Console.ReadLine());

            Console.WriteLine($"{x} + {y} = {x + y}");
            Console.WriteLine($"{x} - {y} = {x - y}");
            Console.WriteLine($"{x} * {y} = {x * y}");
            double z = x / y;
            Console.WriteLine($"{x} * {y} = {z}");
        }
    }
}
