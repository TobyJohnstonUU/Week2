using System;
using System.Diagnostics.Metrics;
using System.Text;
#region Task 1: Create a PrintMenu method
void Main()
{
    /*int input = 9;
    string output = "";
    while (input != 0)
    {
        PrintMenu();
        input = InputOption();
        output = GetMessage(input);
        Console.WriteLine($"{output}");
    } */
    Cipher();
}

Main();

void PrintMenu()
{
    Console.WriteLine("Please enter a valid option from below: ");
    Console.WriteLine("1. French");
    Console.WriteLine("2. Spanish");
    Console.WriteLine("3. German");
    Console.WriteLine("4. Italian");
    Console.WriteLine("0. Exit program");
}
#endregion

#region Task 2: Create GetOption() method
int InputOption()
{
    try
    {
        int option = Convert.ToInt16(Console.ReadLine());
        return option;
    }
    catch (Exception e) 
    { 
        Console.WriteLine($"Error: {e.Message}, please enter a valid input");
    }
    return 0;
}
#endregion

#region Task 3: Create GetMessage() method
string GetMessage(int input)
{
    string choice = "";
    switch (input)
    {
        case 0: choice = "Goodbye"; Environment.Exit(0);  break;
        case 1: choice = "Bonjour"; return choice;
        case 2: choice = "Hola"; return choice;
        case 3: choice = "Hallo"; return choice;
        case 4: choice = "Ciao"; return choice;
    }
    return choice;
}
#endregion

#region Task 5: Count words
int WordCount()
{
    int count = 0;
    string input = "";
    Console.WriteLine("Please enter a sequence of words, start every word with uppercase");
    input = Console.ReadLine();
    foreach (char c in input)
    {
        if (Char.IsUpper(c))
        {
            count++;
        }
    }
    return count;
}
#endregion

#region Task 6: Cipher

void Cipher()
{
    Console.WriteLine("Enter a String: ");
    string plaintext = Convert.ToString(Console.ReadLine());
    Console.WriteLine("Enter a number of rotations: ");
    int rotations = Convert.ToInt32(Console.ReadLine());
    string encoded = Encrypt(plaintext, rotations);
}
string Encrypt(string plaintext, int key)
{
    StringBuilder output = new StringBuilder();
    for (int i = 0; i < plaintext.Length; i++)
    {
        if (!char.IsLetter(plaintext[i])) { continue; }
        char letter = char.IsUpper(plaintext[i]) ? 'A' : 'a';
        char ch = (char)(((plaintext[i] +key)-letter) % 26 + letter);
        output.Append(ch);
    }
    return output.ToString();
}

string Decrypt (string encoded, int key)
{
    return Encrypt(encoded, 26 - key);
}
#endregion