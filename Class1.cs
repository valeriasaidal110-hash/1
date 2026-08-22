double res;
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
}



