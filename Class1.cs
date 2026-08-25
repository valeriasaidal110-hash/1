<<<<<<< HEAD
﻿class Program
{
    static void Main()
    {
        double res;
        double num_1 = 0;
        double num_2 = 0;

        num_1 = EnterNum1(num_1);

            Console.WriteLine("выберите операцию:");
            string? operation = Console.ReadLine();

            switch (operation)
            {
                case "+":
                    num_2 = EnterNum2(num_2);
                    res = num_1 + num_2;
                    Console.WriteLine($"результат: {res}");
                    break;

                case "-":
                    num_2 = EnterNum2(num_2);
                    res = num_1 - num_2;
                    Console.WriteLine($"результат: {res}");
                    break;

                case "*":
                    num_2 = EnterNum2(num_2);
                    res = num_1 * num_2;
                    Console.WriteLine($"результат: {res}");
                    break;

                case "/":
                    num_2 = EnterNum2(num_2);
                    if (num_2 == 0)
                    {
                        Console.Write("делить на 0 низя");
                    }
                    else
                    {
                        res = num_1 / num_2;
                        Console.WriteLine($"результат: {res}");
                    }
                    break;

                default:
                    Console.WriteLine("такого мы не можем");
                    break;
            }   
    }

    static double EnterNum1(double num_1)
    {
        bool number;

        do
        {
            Console.WriteLine("введите первое число:");
            string? n_1 = Console.ReadLine();

            number = double.TryParse(n_1, out num_1);
            if (!number)
            {
                Console.WriteLine("введено некорректное значение, попробуйте еще раз");
            }
        }
        while (!number);

        return num_1;
    }

    static double EnterNum2(double num_2)
    {
        bool number;

        do
        {
            Console.WriteLine("введите второе число:");
            string? n_2 = Console.ReadLine();

            number = double.TryParse(n_2, out num_2);

            if(!number)
            {
                Console.WriteLine("введено некорректное значение, попробуйте еще раз");
            }
        }
        while (!number);

        return num_2;
    }
=======
﻿double res;
double num_1;
double num_2;

Console.WriteLine("введите первое число:");
string? n_1 = Console.ReadLine();

bool number = double.TryParse(n_1, out num_1);

if (number)
{
    Console.WriteLine("выберите операцию:");
    string? operation = Console.ReadLine();

    if (operation == "+")
    {
        Console.WriteLine("введите второе число:");
        string? n_2 = Console.ReadLine();

        number = double.TryParse(n_2, out num_2);

        if (number)
        {
            res = num_1 + num_2;
            Console.WriteLine($"результат: {res}");
        }
        else
        {
            Console.Write("введено некорректное значение");
        }
    }
    else if (operation == "-")
    {
        Console.WriteLine("введите второе число:");
        string? n_2 = Console.ReadLine();

        number = double.TryParse(n_2, out num_2);

        if (number)
        {
            res = num_1 - num_2;
            Console.WriteLine($"результат: {res}");
        }
        else
        {
            Console.Write("введено некорректное значение");
        }
    }
    else if (operation == "*")
    {
        Console.WriteLine("введите второе число:");
        string? n_2 = Console.ReadLine();

        number = double.TryParse(n_2, out num_2);

        if (number)
        {
            res = num_1 * num_2;
            Console.WriteLine($"результат: {res}");
        }
        else
        {
            Console.Write("введено некорректное значение");
        }
    }
    else if (operation == "/")
    {
        Console.WriteLine("введите второе число:");
        string? n_2 = Console.ReadLine();

        number = double.TryParse(n_2, out num_2);

        if (number)
        {
            if (num_2 == 0)
            {
                Console.Write("делить на 0 низя");
            }
            else
            {
                res = num_1 / num_2;
                Console.WriteLine($"результат: {res}");
            }
        }
        else
        {
            Console.Write("введено некорректное значение");
        }
    }
    else
    {
        Console.Write("такого мы не можем");
    }
}
else
{
    Console.Write("введено некорректное значение");
>>>>>>> e1dc1f6c84629e4452ed9fb84ccd6be8faab3ab7
}



