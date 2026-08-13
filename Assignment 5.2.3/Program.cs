Console.Write("How many numbers to print : ");

int number = int.Parse(Console.ReadLine()!);

PrintNumbers(number);
Console.WriteLine();

static void PrintNumbers(int number)
{
    if (number == 0)
    {
        return;
    }

    Console.Write(number + " ");
    PrintNumbers(number - 1);
}
