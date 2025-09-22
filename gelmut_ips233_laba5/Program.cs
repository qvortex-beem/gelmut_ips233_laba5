//void SayHello() => Console.WriteLine("Hello");
//SayHello();
//void Game(string MyGame) => Console.WriteLine(MyGame);
//Game("GTA V");

//Console.Write("Введите свое имя: ");
//string inputName = Console.ReadLine();
//Console.Write("Введите ваш язык (русский, немецкий, английский): ");
//string language = Console.ReadLine().ToLower();
//switch (language)
//{
//    case "русский": SayHelloRu(); break;
//    case "английский": SayHelloEn(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден"); break;
//}
//void SayHelloRu() => Console.WriteLine($"Привет {inputName}");
//void SayHelloEn() => Console.WriteLine($"hello {inputName}");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {inputName}");

//void print(string str) => Console.WriteLine(str);
//print("я могу сказать тебе о том, что я больше не буду лгать");

//void Sum(int x, int y) => Console.WriteLine(x+y);
//Sum(3,2);

//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);

//void PrintPerson(string personName = "Неизвестно", int age = 18, string vuz = "Неизвестно") => Console.WriteLine($"Имя: {personName}, возраст: {age}, вуз: {vuz}");
//PrintPerson(personName: "некто из сан-франциско", age: -94, vuz: "государственный университет некоторой забугорной губернии");
//PrintPerson();

//string GetMessage() => "Hello";
//int GetNumber() => 10;

//Console.WriteLine(GetMessage());
//Console.WriteLine(GetNumber());

//int number = Convert.ToInt32(Console.ReadLine());
//void CheckValue(int number)
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Число отрицательное");
//        return;
//    }
//    Console.WriteLine("Число положительное");
//}
//CheckValue(number);

//Random random = new Random();
//int number = random.Next(1,100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() => Console.WriteLine("Здравствуйте, добро пожаловать в наш консольный прогноз погоды!");
//string GetWeather()
//{
//    string[] weathers = ["солнечно", "пасмурно", "дождливо", "ураган", "переменная облачность", "переменная ясность", "штиль", "морозно", "погода еще определяется, зайдите попозже"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//void ShowGoodbyeMessage() => Console.WriteLine("Хорошего дня!");

//ShowWelcomeMessage();
//Console.WriteLine($"Сегодня {GetWeather()}");
//ShowGoodbyeMessage();

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//Console.WriteLine(Factorial(5));

//void Compare(int[] numbers1, int[] numbers2)
//{
//    int numbers1Sum = Sum(numbers1);
//    int numbers2Sum = Sum(numbers2);
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("Сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("сумма чисел из массива numbers2 больше");
//    else
//        Console.WriteLine("суммы чисел обоих массивов равны");

//    int Sum(int[] numbers)
//    {
//        int result = 0;
//        foreach (int number in numbers)
//            result += number;
//        return result;
//    }
//}

//int[] numbers1 = [1, 2, 3];
//int[] numbers2 = [4, 5, 6, 7];
//Compare(numbers1, numbers2);

//int Sum(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;
//    foreach (int number in numbers)
//    { 
//        if (IsPassed(number, lim: limit)) result += number;
//    }
//    return result;
//    static bool IsPassed(int number, int lim)
//    {
//        return number > lim;
//    }
//}

//int[] numbers1 = [-3,-2,-1,0,1,2,3];
//int[] numbers2 = [3, -4, 5, -6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sum(numbers2));

// задание 1 тест
/*
1. ничего
2. void ShowWelcomeMessage()
3. метод выполнится с значениями по умолчанию
4. void PrintNumber(int number)
5. PrintMessage('Hello, World!')
 */

// задание 2
//void GreetUser(string username) => Console.WriteLine($"Привет, {username}! Добро пожаловать в программу!");
//Console.Write("Введите свое имя: ");
//GreetUser(Console.ReadLine());

// задание 3
//int AddNumbers(int a, int b) => a+b;

// задание 4
//bool IsEven(int number)
//{
//    if (number%2 == 0) {  return true; }
//    return false;
//}

// задание 5
//int FindMax(int[] list)
//{
//    int max = 0;
//    foreach (int number in list) { if (number > max) max = number; }
//    return max;
//}

// задание 6
//double ConvertCelsiusToFahrenheit(double C) => C * 9 / 5 + 32;

// задание 7
//int CountVowels(string str)
//{
//    int a = 0;
//    foreach (char s in str)
//    {
//        switch (s)
//        {
//            case 'a':
//            case 'e':
//            case 'i':
//            case 'o':
//            case 'u':
//                a++;
//                break;
//        }
//    }
//    return a;
//}

// задание 8
//string GeneratePassword(int length) {
//    string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
//    Random rnd = new Random();
//    string password = "";
//    for (int i = 0; i < length; i++) 
//        password += chars[rnd.Next(chars.Length)];
//    return password;
//}
//Console.WriteLine(GeneratePassword(10));

// задание 9
//void IsPalindrome(string word)
//{
//    string drow = "";
//    for (int i = word.Length-1; i >= 0; i--) { drow += word[i]; }
//    if (word == drow) { Console.WriteLine("слово является палиндромом"); }
//    else { Console.WriteLine("слово не является палиндромом"); }
//}

// задание 10
//int[] ReverseArray(int[] array)
//{
//    int[] yarra = new int[array.Length];
//    for (int i = array.Length - 1; i >= 0; i--)
//    {
//        yarra[array.Length - i - 1] = array[i];
//    }
//    return yarra;
//}

// задание 11
//Console.Write("какую операцию вы хотите выполнить? (1,2,3,4)\n" +
//    "1. Сложение \n" +
//    "2. Вычитание \n" +
//    "3. Умножение \n" +
//    "4. Делений \n" +
//    "вы выбрали: ");
//int opp = Convert.ToInt32(Console.ReadLine())-1;
//Console.WriteLine("Введите два числа для операции");
//int a = Convert.ToInt32(Console.ReadLine());
//int b = Convert.ToInt32(Console.ReadLine());
//switch (opp)
//{
//    case 0: add(a, b); break;
//    case 1: notadd(a, b); break;
//    case 2: mult(a, b); break;
//    case 3: div(a, b); break;
//}

//void add(int a, int b) { Console.WriteLine($"результат операции: {a+b}"); }
//void notadd(int a, int b) { Console.WriteLine($"результат операции: {a-b}"); }
//void mult(int a, int b) { Console.WriteLine($"результат операции: {a*b}"); }
//void div(int a, int b) { Console.WriteLine($"результат операции: {a/b}"); }

// задание 12
//void PrintPrimesUpTo(int n)
//{ 
//    for (int i = 1; i < n; i++)
//    {
//        if (IsPrime(i)) Console.Write($"{i} ");
//    }
//    bool IsPrime(int num)
//    {
//        for (int i = 2; i < num; i++) { if (num % i == 0) return false; }
//        return true;
//    }
//}