for (int i = 1; i <= 3; i++)
{
    for (int sp = 2; sp >= i; sp--)
    {
        Console.Write(" ");
    }
    for (int j = 1; j <= 2 * i - 1; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();

}