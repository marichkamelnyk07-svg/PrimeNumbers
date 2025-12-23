Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Задайте діапазон пошуку");
int input = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Прості числа від 2 до {input}:");
for (int i = 2; i <= input; i++)
{
    if (IsPrime(i))
    {
        Console.Write(i + " ");
    }
}
Console.WriteLine();

static bool IsPrime(int number)
{
    if (number <= 1) return false;
    if (number <= 3) return true;
    if (number % 2 == 0 || number % 3 == 0) return false;

    for (int i = 5; i * i <= number; i = i + 6)
    {
        if (number % i == 0 || number % (i + 2) == 0)
            return false;
    }
    return true;
}