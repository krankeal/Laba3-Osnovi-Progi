
using System;
using System.Text;
using System.Diagnostics;

class Program
{
    static int ReadInt(string message) // целое число
    {
        int number;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка, нужно ввести целое число!!!");
            Console.ResetColor();

            Console.Write(message);
        }

        return number;
    }

    static double ReadDouble(string message) // число с запятой
    {
        double number;

        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка, нужно ввести число!!!");
            Console.ResetColor();

            Console.Write(message);
        }

        return number;
    }

    static int[] CreateArray(int n) //массив и заполнение
    {
        int[] array = new int[n];

        Random random = new Random();

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = random.Next(0, 100);
        }

        return array;
    }

    static int ReadArrayLength() //длина массива 
    {
        int n;

        do
        {
            n = ReadInt("Укажите длинну массива: ");

            if (n <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка, длинна массива должна быть больше 0!!!");
                Console.ResetColor();
            }

        } while (n <= 0);

        return n;
    }

    static void PrintArray(int[] array) //вывод масс
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, т.к. они очень длинные :(((");
        }
        else
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + "   ");
            }

            Console.WriteLine();
        }
    }

    static int[] CopyArray(int[] array) //копирка массива
    {
        int[] newArray = new int[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            newArray[i] = array[i];
        }

        return newArray;
    }

    static int[] BubbleSort(int[] array) //пузырёк
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - 1 - i; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];

                    array[j] = array[j + 1];

                    array[j + 1] = temp;
                }
            }
        }

        return array;
    }

    static int[] InsertionSort(int[] array) //вставки
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];

            int j = i - 1;

            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];

                j--;
            }

            array[j + 1] = key;
        }

        return array;
    }

    static void SortMenu() // 3. сортировка
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("СОРТИРОВКА МАССИВА");
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("1. Сортировка пузырьком");
        Console.WriteLine("2. Сортировка вставками");
        Console.WriteLine();

        int n = ReadArrayLength();

        int[] array = CreateArray(n);

        int[] arrayBubble = CopyArray(array);
        int[] arrayInsertion = CopyArray(array);

        Console.WriteLine();
        Console.WriteLine("Исходный массив:");
        PrintArray(array);
        Console.WriteLine();

        Stopwatch timeBubble = new Stopwatch(); //скока буббле
        timeBubble.Start();
        arrayBubble = BubbleSort(arrayBubble);
        timeBubble.Stop();

        Stopwatch timeInsertion = new Stopwatch(); // скока вставки
        timeInsertion.Start();
        arrayInsertion = InsertionSort(arrayInsertion);
        timeInsertion.Stop();

        Console.WriteLine("Сортировка пузырьком:");
        PrintArray(arrayBubble);
        Console.WriteLine("Время выполнения: " + timeBubble.Elapsed.TotalMilliseconds + "мс");
        Console.WriteLine();

        Console.WriteLine("Сортировка вставками:");
        PrintArray(arrayInsertion);
        Console.WriteLine("Время выполнения: " + timeInsertion.Elapsed.TotalMilliseconds + " мс");

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;


        if (timeBubble.Elapsed < timeInsertion.Elapsed)
        {
            Console.WriteLine("Сортировка пузырьком выполнилась быстрее.");
        }
        else if (timeBubble.Elapsed > timeInsertion.Elapsed)
        {
            Console.WriteLine("Сортировка вставками выполнилась быстрее.");
        }
        else
        {
            Console.WriteLine("Время выполнения сортировок одинаковое.");
        }

        Pause();

        Console.ResetColor();
    }

    // Информация об авторе
    static void Author()
    {
        Console.Clear();

        Console.WriteLine();
        Console.WriteLine("Об авторе:");

        Console.WriteLine("ФИО: Аксинина Алиса Алексеевна ;))");
        Console.WriteLine("Группа: 6101-090301D");

        Console.WriteLine(@"
             @..@
            (----)
           ( >__< )
            ^^  ^^
");

        Pause();
    }

    // Метод для вычисления функции
    static double CalculateFunction(double a, double b)
    {
        double y = Math.Pow(Math.Log(b), 2) / (Math.Cos(a) - 1);
        return y;
    }
    static void Game() //игра
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Игра \"Отгадай ответ\"");
        Console.ResetColor();

        Console.WriteLine("Функция:");
        Console.WriteLine("  ln²(b)");
        Console.WriteLine("───────────");
        Console.WriteLine("(cos(a) - 1)");
        Console.WriteLine();

        double a;
        double b;

        do
        {
            a = ReadDouble("Введите a: ");

            if (Math.Cos(a) - 1 == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка! При таком a знаменатель равен нулю!");
                Console.ResetColor();
            }

        } while (Math.Cos(a) - 1 == 0);

        do
        {
            b = ReadDouble("Введите b: ");

            if (b <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка! b должно быть больше нуля!");
                Console.ResetColor();
            }

        } while (b <= 0);

        double y = CalculateFunction(a, b);

        y = Math.Round(y, 2);

        Console.WriteLine();
        Console.WriteLine("Значения введены правильно!");
        Console.WriteLine("Попробуйте угадать ответ :)");
        Console.WriteLine();

        GuessGame(y);

        Pause();
    }

    static void GuessGame(double y) //1. ИГРА
    {
        int attempts = 3;
        bool win = false;

        while (attempts > 0 && win == false)
        {
            double answer = ReadDouble("Введите ваш ответ: ");

            answer = Math.Round(answer, 2);

            attempts--;

            if (answer == y)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Ответ верный!");
                Console.ResetColor();

                Console.WriteLine("Вы выиграли!!!!!");

                win = true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ответ неверный!");
                Console.ResetColor();

                if (attempts > 0)
                {
                    Console.WriteLine("Осталось попыток: " + attempts);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Вы проиграли!((");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Правильный ответ: " + y);
                    Console.ResetColor();
                }
            }
        }
    }


    static bool ExitProgram() //4. ВЫХОД
    {
        string answerExit = "";

        while (answerExit != "д" && answerExit != "н")
        {
            Console.Write("Вы хотите выйти? (д/н): ");

            answerExit = Console.ReadLine().ToLower();

            if (answerExit != "д" && answerExit != "н")
            {
                Console.WriteLine("Ошибка! Введите только д или н!");
            }
        }

        if (answerExit == "д")
        {
            Console.WriteLine("Программа завершена!");

            return true;
        }
        else
        {
            Console.WriteLine("Возвращаемся в меню!");

            return false;
        }
    }

    static void Pause() //жмяк клавиши
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу...");
        Console.ReadKey();
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        bool exit = false;
        int menu = 1;

        while (exit == false)
        {
            Console.Clear();

            Console.WriteLine(@"
             /\_____/\ 
            /  o   o  \
           ( ==  ^  == )
            )         (
           (           )
          (  (       )  )
         (__(__)___(__)__)
              /     \
             /       \
            /_________\
           .-""""""""""""""""""-.
       /   М Я У - М Я У   \
      /_____________________\
");

            Console.WriteLine("Меню:");

            if (menu == 1)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("> 1. ИГРА");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("  1. ИГРА");
            }

            if (menu == 2)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("> 2. АВТОР");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("  2. АВТОР");
            }

            if (menu == 3)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("> 3. СОРТИРОВКА МАССИВА");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("  3. СОРТИРОВКА МАССИВА");
            }

            if (menu == 4)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("> 4. ВЫХОД");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("  4. ВЫХОД");
            }

            ConsoleKeyInfo key = Console.ReadKey();

            if (key.Key == ConsoleKey.UpArrow)
            {
                menu--;
            }

            if (key.Key == ConsoleKey.DownArrow)
            {
                menu++;
            }

            if (menu > 4)
            {
                menu = 1;
            }

            if (menu < 1)
            {
                menu = 4;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                switch (menu)
                {
                    case 1:
                        Game();
                        break;

                    case 2:
                        Author();
                        break;

                    case 3:
                        SortMenu();
                        break;

                    case 4:
                        exit = ExitProgram();   
                        break;
                }
            }
        }
    }
}
