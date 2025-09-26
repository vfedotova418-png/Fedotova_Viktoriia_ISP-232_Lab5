//void SayHello() => Console.WriteLine("Hello");
//SayHello();

//Задача 1
//void Game() {
//    string myGame = "Hollow Knight";
//    Console.WriteLine(myGame);
//}
//Game();

//Console.Write("Введите своё имя: ");
//string? name = Console.ReadLine();
//Console.Write("Введите ваш язык (русский, немецкий, английский): ");
//string language = Console.ReadLine()!.ToLower();
//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
//switch (language) {
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден!"); break;
//}

//void Print(string message) {
//    Console.WriteLine(message);
//}
//Print(message:"Привет");
//Console.WriteLine("Как тебя зовут?");
//Console.Write("Введите своё имя: ");
//string? name = Console.ReadLine();
//Print(message:$"Твоё имя : {name}");

//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine($"{x} + {y} = {result}");
//}
//Sum(10, 20);
//Console.Write("Введите переменную x: ");
//int x = Convert.ToInt32(Console.ReadLine());
//Console.Write("Введите переменную y: ");
//int y = Convert.ToInt32(Console.ReadLine());
//Sum(x, y);

//Задача 2
//void PrintPerson(string personName, int age) {
//    Console.WriteLine($"Имя: {personName}, возраст: {age}");
//}
//PrintPerson("Владимир", 32);

//void Person(string name, int age = 18, string vuz = "ВФ ВолГУ") => Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}");
//Person("Александр");
//Person("Иван", 30);
//Person("Дмитрий", 20, "МГУ");
//Person(age: 30, name: "Иван");
//Person(vuz: "МГУ", age: 20, name: "Дмитрий");

//string GetMessage() {
//    return "Hello";
//}
//Console.WriteLine(GetMessage());

//int Sum(int a, int b) {
//    return a + b;
//}
//Sum(10, 20);

//int number = Convert.ToInt32(Console.ReadLine());
//void CheckValue(int number) {
//    if (number < 0) {
//        Console.WriteLine("Отрицательное число");
//        return;
//    }
//    Console.WriteLine("Положительное число");
//}
//CheckValue(number);

//string GetMessage() {
//    return 3;
//}

//string GetMessage() {
//    return "Hello";
//}
//string message = GetMessage();
//Console.WriteLine(message);

//string GetMessage() {
//    return "Hello";
//}
//void PrintMessage(string message) {
//    Console.WriteLine(message);
//}
//PrintMessage(GetMessage());

//string GetMessage() => "hello";
//int Sum(int x, int y) => x + y;

//string GetHello() {
//    return "Hello";
//    Console.WriteLine("After return");
//}

//void PrintPerson(string name, int age) {
//    if (age > 120 || age < 1) {
//        Console.WriteLine("Недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"Имя: {name} Возраст: {age}");
//}
//PrintPerson("Алексей", 32);
//PrintPerson("Dunkan", 1234);

//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"Случайное число: {number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"Случайное число: {randomDouble}");

//void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
//void ShowGoodbyeMessage() => Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
//string GetWeather() {
//    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//ShowWelcomeMessage();
//string currentWeather = GetWeather();
//Console.WriteLine($"Погода на сегодня: {currentWeather}");
//ShowGoodbyeMessage();

//int Factorial(int n) {
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(4);
//int factorial2 = Factorial(5);
//int factorial3 = Factorial(6);
//Console.WriteLine($"Факториал числа 4 = {factorial}");
//Console.WriteLine($"Факториал числа 5 = {factorial2}");
//Console.WriteLine($"Факториал числа 6 = {factorial3}");

//void Compare(int[] numbers1, int[] numbers2) {
//    int numbers1Sum = 0;
//    int numbers2Sum = 0;
//    foreach (int number in numbers1)
//        numbers1Sum += number;
//    foreach (int number in numbers2)
//        numbers2Sum += number;
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else
//        Console.WriteLine("сумма чисел обоих равны");
//}
//int[] numbers1 = [1, 2, 3];
//int[] numbers2 = [3, 4, 5, 6, 7];
//Compare(numbers1, numbers2);
//void Compare(int[] numbers1, int[] numbers2) {
//    int numbers1Sum = Sum(numbers1);
//    int numbers2Sum = Sum(numbers2);
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else
//        Console.WriteLine("сумма чисел обоих равны");
//    return;

//    int Sum(int[] numbers) {
//        int result = 0;
//        foreach (int number in numbers)
//            result += number;
//        return result;
//    }
//}

//int Sum(int[] numbers) {
//    int limit = 0;
//    int result = 0;
//    foreach (int number in numbers) {
//        if (IsPassed(number, limit)) result += number;
//    }
//    return result;
//    static bool IsPassed(int number, int lim) {
//        return number > lim;
//    }
//}
//int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
//int[] numbers2 = [3, -4, 5, -6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sum(numbers2));

using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace Fedotova_Viktoriia_ISP_232_Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Тест
            //1.Какой тип данных возвращает метод, если его сигнатура начинается с ключевого слова 'void'?
            //  Ничего
            //2.Какой из следующих методов является примером метода без параметров?
            //  void ShowWelcomeMessage()
            //3.Что произойдёт, если вызвать метод с параметрами, но не передать аргументы
            //  Метод вызовет ошибку компиляции/выполнится с значениями по умолчанию если они установлены
            //4.Какой из следующих методов является примером метода с параметрами?
            //  void PrintNumber(int number)
            //5.Какой из следующих вызовов метода является корректным для метода с параметрами 'void PrintMessage(string message)'?
            //  PrintMessage("Hello, World!")

            //Задание 1
            Console.WriteLine("Задание 1");
            Console.WriteLine();
            void GreetUser(string name) => Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            GreetUser("Виктория");
            Console.WriteLine();

            //Задание 2
            Console.WriteLine("Задание 2");
            Console.WriteLine();
            int AddNumbers(int x, int y) {
                return x + y;
            }
            Console.WriteLine(AddNumbers(2, 3));
            Console.WriteLine();

            //Задание 3
            Console.WriteLine("Задание 3");
            Console.WriteLine();
            bool IsEven(int num) {
                if (num % 2 == 0 || num != 0)
                    return true;
                else
                    return false;
            }
            Console.WriteLine(IsEven(6));
            Console.WriteLine();

            //Задание 4
            Console.WriteLine("Задание 4");
            Console.WriteLine();
            int FindMax(int[] numbers) {
                int max = 0;
                foreach (int number in numbers) {
                    if (number > max)
                        max = number;
                }
                return max;
            }
            Console.WriteLine(FindMax([1, 2, 4, 5, 6, 8]));
            Console.WriteLine();

            //Задание 5
            Console.WriteLine("Задание 5");
            Console.WriteLine();
            double ConvertCelsiusToFahrenheit(double celsius) {
                return celsius * 9 / 5 + 32;
            }
            Console.WriteLine(ConvertCelsiusToFahrenheit(32.0));
            Console.WriteLine();

            //Задание 6
            Console.WriteLine("Задание 6");
            Console.WriteLine();
            int CountVowels(string stroka) {
                char[] vowels = ['a', 'e', 'i', 'o', 'u'];
                int sum = 0;
                foreach (char letter in stroka) {
                    foreach (char charcater in vowels) {
                        if (letter == charcater)
                            sum += 1;
                    }
                }
                return sum;
            }
            Console.WriteLine(CountVowels("akdowjefokmefoopaasasasdaw"));
            Console.WriteLine();

            //Задание 7
            Console.WriteLine("Задание 7");
            Console.WriteLine();
            string GeneratePassword(int length) {
                Random random = new Random();
                string password = "";
                string chars = "abcdefghijklmnopqrstuvwxyz1234567890";
                for (int i = 0; i < length; i++) {
                    password += chars[random.Next(0, chars.Length)];
                }
                return password;
            }
            Console.WriteLine(GeneratePassword(5));
            Console.WriteLine();

            //Задание 8
            Console.WriteLine("Задание 8");
            Console.WriteLine();
            bool IsPalindrome(string strochka) {
                string Reverse(string stroka) {
                    string empty = "";
                    for (int i = stroka.Length - 1; i > -1; i--) {
                        empty += stroka[i];
                    }
                    return empty;
                }
                if (strochka == Reverse(strochka))
                    return true;
                else
                    return false;
            }
            Console.WriteLine(IsPalindrome("toot"));
            Console.WriteLine();

            //Задание 9
            Console.WriteLine("Задание 9");
            Console.WriteLine();
            object[] ReverseArray(object[] massiv) {
                object[] reverse = (object[])massiv.Clone();
                for (int i = massiv.Length - 1, j = 0; i > -1; i--, j++) {
                    reverse[j] = massiv[i];
                }
                return reverse;
            }
            object[] asdf = [1, 2, 3, 4, 5];
            object[] asdf1 = ReverseArray(asdf);
            foreach (object item in asdf1) {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
            Console.WriteLine();

            //Задание 10
            Console.WriteLine("Задание 10");
            Console.WriteLine();
            int Sum(int x, int y) {
                return x + y;
            }
            int Diff(int x, int y)
            {
                return x - y;
            }
            int Mul(int x, int y)
            {
                return x * y;
            }
            int Div(int x, int y)
            {
                return x / y;
            }
            Console.WriteLine("Выберите операцию:\n1.Сложение\n2.Вычитание\n3.Умножение\n4.Деление");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите два числа: ");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            switch (choice) {
                case 1: Console.WriteLine(Sum(x, y)); break;
                case 2: Console.WriteLine(Diff(x, y)); break;
                case 3: Console.WriteLine(Mul(x, y)); break;
                case 4: Console.WriteLine(Div(x, y)); break;
                default: Console.WriteLine("Нет такой операции!"); break;
            }
            Console.WriteLine();

            //Задание 11
            Console.WriteLine("Задание 11");
            Console.WriteLine();
            bool IsPrime(int number) {
                bool check = true;
                if (number == 1)
                    return true;
                for (int i = 2; i < number; i++) {
                    if (number % i == 0)
                        check = false;
                        break;
                }
                return check;
            }
            void PrintPrimesUpTo(int n) {
                for (int i = 1; i <= n; i++) {
                    if (IsPrime(i) == true)
                        Console.Write($"{i} ");
                }
            }
            Console.WriteLine("Введите число n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            PrintPrimesUpTo(n);
            Console.WriteLine();
        }
    }
}
