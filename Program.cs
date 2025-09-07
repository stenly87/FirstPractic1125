using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FirstPractic1125
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*

    int number = 10;
    byte b = 0;

    // преобразование типов данных
    // явное преобразование:
    // тип название = (тип)название2;

    number = (int)b;
    // неявное преобразование:
    //b = number; // ошибка, потому что int - 4 байта
    // byte - 1 байт
    number = b;
    // пример преобразование с усеканием
    b = (byte)number;
    // преобразование дробных и целых
    float f = number;
    number = (int)f;
    f = 1.5f;
    // метод для вывода инфы на консоль
    Console.WriteLine();
    Console.WriteLine(number);
    Console.WriteLine(number + b);
    Console.WriteLine(f);
    Console.WriteLine("Пример строки");
    // вывод интерполированной строки
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Number = {number}");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Number = {0} {1} {1} {1}", number, f);
    Console.ForegroundColor = ConsoleColor.White;

    /*
    string str = Console.ReadLine();
    Console.WriteLine(str);
    // Console.Read - возвращает код одного
    // символа
    int test = Console.Read();
    Console.WriteLine(test);
    // Console.ReadKey - возвращает инфу
    // о нажатой клавише
    var key = Console.ReadKey();
    Console.WriteLine(key.Key); 
    */

            /* многострочный комментарий 
            // однострочный комментарий
            // пример небезопасного преобразования
            // строки в int
            number = int.Parse(Console.ReadLine());
            string str = Console.ReadLine();
            // пример безопасного преобразования
            bool success = int.TryParse(str, out number);
            // создание переменной при преобразовании
            int.TryParse(str, out int newInt);
            Console.WriteLine(newInt);
            // другой вариант преобразования
            newInt = Convert.ToInt32(str);
            short sh = Convert.ToInt16(str);

            // преобразование символов
            // символ будет выбран из таблицы UTF8 по
            // индексу number
            char c = (char)number;
            // получить индекс символа из таблицы UTF8
            number = c;

            // операции над простыми данными
            // математические: +-*%/
            int summa = number + sh;
            int mult = number * sh;
            int dev = number / sh; // деление при обоих целых операндах производит целое
            double dev1 = number / (double)sh;// деление целых с остатком
            int minus = number - sh;
            // % - деление с возращением остатка
            int ostatok = number % sh;
            int a = 15 % 10; // a = 5
            int a2 = 135 % 100 / 10; // a2 = 3

            // логические операции
            // ! - отрицание
            // & - логическое И
            // | - логическое ИЛИ
            // && - краткий И
            // || - краткое ИЛИ
            // && и || могут вычислять только левый операнд

            bool b1 = true, b2 = false, b3 = true;
            bool boolResult = !((b1 && b2) || (!b2 || (b1 && b3)));

            // побитовые операции
            number = 1;
            int number2 = 2;
            int numResult = number | number2;
            // последние 8 бит чисел:
            //number    0000 0001 = 1
            //number2   0000 0010 = 2
            //numResult 0000 0011 = 3

            int numResult2 = number & number2;
            //numResult2 0000 0000
            // побитовое отрицание
            int numResult3 = ~number;
            // ... 1111 1110 = -2
            Console.WriteLine(numResult3);

            int numResult4 = number << 2;// 2 разряда налево
                                         // 0000 0100 = 4
            Console.WriteLine(numResult4);
            numResult4 = numResult4 >> 1; // 1 разряд направо
                                          // 0000 0010 = 2
            Console.WriteLine(numResult4);

            // операции отношения, результат всех bool
            // > < <= >= == !=

            double x = 1, y = 2;

            double result = Math.Pow((x + 1) / (x - 1), x) +
                18 * x * (y * y);

            */
            short x = 10;

            double p = Math.PI;
            double e = Math.E;

            double ctan = (1 / Math.Tan(p)); // катангенс

            double x3 = Math.Pow(x, 3); // возведение в степень
            double sqrl = Math.Sqrt(x3); // корень квадратный

            double module = Math.Abs(sqrl); // модуль числа

            double l10 = Math.Log(module); // log 10

            Console.WriteLine("Введите 3 числа, нажимая enter после каждого");
            double.TryParse(Console.ReadLine(), out double a);
            double.TryParse(Console.ReadLine(), out double b);
            double.TryParse(Console.ReadLine(), out double c);

            double result = Math.Cos(a) * b / Math.Sqrt(b - c);

            Console.WriteLine($"Результат: {result}");
        }
    }
}
