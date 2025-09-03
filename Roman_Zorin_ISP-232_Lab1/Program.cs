using System;
using System.Xml.Linq;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World!");
            //int a = 5; //Натуральные числа
            //double b = 12.3; //Вещественные числа
            //string city = "Volgograd"; //Строка

            //byte bit1 = 1;
            //byte bit2 = 100;
            //Console.WriteLine($"{bit1}, {bit2}");

            //sbyte bit3 = -101;
            //sbyte bit4 = 102;
            //Console.WriteLine($"{bit3}, {bit4}");

            //short n1 = 1;
            //short n2 = 108;
            //Console.WriteLine($"{n1}, {n2}");

            //ushort n3 = 1;
            //ushort n4 = 102;
            //Console.WriteLine($"{n3}, {n4}");

            //int intg = 10;
            //int intg2 = 0b101;
            //Console.WriteLine($"{intg}, {intg2}");

            //uint intg3 = 10;
            //uint intg4 = 0b101;
            //Console.WriteLine($"{intg3}, {intg4}");

            //long nu1 = -10;
            //long nu2 = 0b101;
            //Console.WriteLine($"{nu1}, {nu2}");

            //ulong nu3 = 10;
            //ulong nu4 = 0b101;
            //Console.WriteLine($"{nu3}, {nu4}");

            //bool alive = true;
            //bool isDead = false;
            //Console.WriteLine($"{alive}, {isDead}");

            //float f1 = 3.14f;
            //float f2 = 30.6f;
            //Console.WriteLine($"{f1}, {f2}");

            //double yNumber1 = 3.14;
            //double yNumber2 = 36.6;
            //Console.WriteLine($"{yNumber1}, {yNumber2}");

            //decimal yN = 4.5m;
            //decimal yN2 = 23.56m;
            //Console.WriteLine($"{yN}, {yN2}");

            //char Sym = 'A';
            //char Sym2 = ' ';
            //Console.WriteLine($"{Sym}, {Sym2}");

            //string hello = "hello";
            //string world = "world";
            //Console.WriteLine($"{hello} {world}");

            //object ob1 = 22;
            //object ob2 = 3.14;
            //object ob3 = "hello code";
            //Console.WriteLine($"{ob1}, {ob2}, {ob3  }");

            //string name = null;
            //Console.WriteLine(name);

            //Console.WriteLine(int.MaxValue);
            //Console.WriteLine(int.MinValue);   
            //Console.WriteLine(double.MaxValue);
            //Console.Write(double.MinValue);

            //string numStr = "123";
            //string nullStr = null;

            ////int number1 = Convert.ToInt32(nullStr);
            ////Console.WriteLine("{number1}");

            //int number2 = int.Parse(nullStr); 
            //Console.WriteLine($"number2 = {number2}");

            //string kello = "hello";
            //Console.WriteLine(kello);
            //Console.WriteLine("Я изучаю C#");
            //Console.WriteLine("Пока, мир...");
            //Console.WriteLine(36.6);

            //int New_P = 101;

            //Task 1
            Console.Write("Введите ваше имя: ");
            string Name = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int Age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {Name}!");
            Console.WriteLine($"Через год тебе будет {Age + 1}!");

            //Task 2

            string game = "ARK";
            int f_d = 14;
            double p = 3.14;
            char l = 'Z';
            Console.WriteLine($"Любимая игра: {game}, Любимая цифра: {f_d}, Число пи: {p}, Любимая Буква: {l}");

            //Task 3

            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power");

            //Task 4

            Console.WriteLine("\"Helo There\"");

            //Task 5

            Console.Write("Введите цену монитора: ");
            int p_m = int.Parse(Console.ReadLine());
            Console.Write("Введите цену сис блока: ");
            int p_sp = int.Parse(Console.ReadLine());
            Console.Write("Введите цену мыши: ");
            int p_mo = int.Parse(Console.ReadLine());

            Console.WriteLine($"Итоговая стоимость покупки: {p_m + p_sp + p_mo}");

            //Task 6
            Console.Write("Введите a: ");
            int a1 = int.Parse(Console.ReadLine());
            Console.Write("Введите b: ");
            int b1 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Если подставить входные данные в пример(3(a+b)^3+275*b^2-127a-41), получится: {3 * Math.Pow(a1 + b1, 3) + 275 * Math.Pow(b1, 2) - 127 * a1 - 41}");

            //Task 7

            Console.Write("Введите ваше имя: ");
            string name2 = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int age2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Привет, {name2}!");
            Console.WriteLine($"Сейчас тебе {age2} лет.");
            Console.WriteLine($"В следующем году тебе будет {age2 + 1}.");

            //Task 8

            string name3 = "Roman";
            int age3 = 18;
            string city2 = "Volzhskiy";
            Console.WriteLine($"{name3}, тебе {age3} лет и ты живешь в городе {city2}");

            //Task 9

            Console.Write("Введите температуру в градусах Цельсия: ");
            double c = double.Parse(Console.ReadLine());

            double f = (c * 9 / 5) + 32;

            Console.WriteLine($"Температура: {f}°F");

        }
    }
}
