Console.Write("Input a string: ");

string text = Console.ReadLine() ?? "";
int index = text.Length - 1;
int length = 0;

// Skip any spaces at the end of the string.
while (index >= 0 && text[index] == ' ')
{
    index--;
}

// Count the characters in the last word.
while (index >= 0 && text[index] != ' ')
{
    length++;
    index--;
}

Console.WriteLine(length);
