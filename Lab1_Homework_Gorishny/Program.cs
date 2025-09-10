namespace Lab1_Homework_Gorishny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Введите первое число: ");
            int x = int.Parse(Console.ReadLine()); 
            Console.WriteLine("Введите второе число: ");
            int y = int.Parse(Console.ReadLine());

            Console.WriteLine($"{x} + {y} = {x + y}");
            Console.WriteLine($"{x} - {y} = {x - y}");
            Console.WriteLine($"{x} * {y} = {x * y}");
            double z = (double)x / y;
            Console.WriteLine($"{x} * {y} = {z}");

            //2 
            Console.WriteLine("Введите имя пользователя: ");
            string? name = Console.ReadLine();
            Console.WriteLine("Введите возраст пользователя: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите любимый язык программирования: ");
            string? lang = Console.ReadLine();

            Console.WriteLine($"Привет, {name}!\nТебе {age} лет.\nТвой любимый язык программирования - {lang}.");

            //3
            Console.WriteLine("Введите a, b, c: ");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            Console.WriteLine($"f(5) = {a}*5^2 + {b}*5 + {c} = {a * Math.Pow(5, 2) + b * 5 + c}");

            //4
            Console.Write("Введите имя: ");
            string? name1 = Console.ReadLine();
            Console.Write("Введите возраст: ");
            int age1 = int.Parse(Console.ReadLine());
            Console.Write("Введите город: ");
            string? city1 = Console.ReadLine();
            Console.Write("Введите любимое число: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Введите температуру в градусах Цельсия° за окном: ");
            int temp1 = int.Parse(Console.ReadLine());

            Console.WriteLine(" ");
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine(" ");

            Console.WriteLine($"Привет, {name1}!\nТебе {age1} лет.\nВ следующем году тебе будет {age1 + 1}.\n\nТы живешь в городе {city1}.\nТвоё любимое число: {num1} (в квадрате: {Math.Pow(num1, 2)})\n\nТемпература за окном:\n- В цельсиях: {temp1}°C\n- В Фаренгейтах: {(temp1 * 9 / 5) + 32}\n");

            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");
        }
    }
}
