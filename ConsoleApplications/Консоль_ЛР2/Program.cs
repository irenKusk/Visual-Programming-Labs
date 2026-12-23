using System.Text;
using static System.Net.Mime.MediaTypeNames;

Console.WriteLine("Работа с классом string");
Console.WriteLine("Введите сообщение:");
string str = Console.ReadLine();
string reverse = "";

for (int i = str.Length - 1; i >= 0; i--) // переворачиваем строку
{
    reverse += str[i];
}

if (str == reverse)
{
    Console.WriteLine("Строка является палиндромом");
}
else
{
    Console.WriteLine("Строка не является палиндромом");
}

Console.WriteLine();
Console.WriteLine("Работа с классом StringBuilder");
Console.WriteLine("Введите сообщение:");
string strDelete = Console.ReadLine();

Console.Write("Введите символ для удаления слов: ");
char symbol = char.Parse(Console.ReadLine());

StringBuilder message = new StringBuilder(strDelete);
string[] words = message.ToString().Split(' ');

StringBuilder result = new StringBuilder();

foreach (string word in words)
{
    // проверка наличия символа в слове
    if (word.IndexOf(symbol.ToString(),StringComparison.OrdinalIgnoreCase) == -1)
    {
        if (result.Length > 0)
        {
            result.Append(" ");
        }
        result.Append(word);
    }
}

Console.WriteLine("Результат обработки сообщения:");
Console.WriteLine(result);

Console.ReadKey();
