Console.Write("Input a string : ");

string input = Console.ReadLine() ?? "";

bool IsPalindrome(string text, int left, int right)
{
    if (left >= right)
    {
        return true;
    }

    if (text[left] != text[right])
    {
        return false;
    }

    return IsPalindrome(text, left + 1, right - 1);
}

if (IsPalindrome(input, 0, input.Length - 1))
{
    Console.WriteLine("The string is Palindrome.");
}
else
{
    Console.WriteLine("The string is not Palindrome.");
}
