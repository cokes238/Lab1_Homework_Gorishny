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

            //2 
            Console.WriteLine("Введите имя пользователя: ");
            string? name = Console.ReadLine();
            Console.WriteLine("Введите возраст пользователя: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите любимый язык программирования: ");
            string? lang = Console.ReadLine();

            Console.WriteLine($"Привет, {name}!\nТебе {age} лет.\nТвой любимый язык программирования - {lang}.");
        }
    }
}
