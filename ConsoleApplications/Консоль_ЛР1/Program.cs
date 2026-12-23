Random rnd = new Random();

Console.WriteLine("Введите количество строк: ");
int m = int.Parse(Console.ReadLine());

Console.WriteLine("Введите количество столбцов: ");
int n = int.Parse(Console.ReadLine());

int[,] matrix = new int [m,n];
for (int i =0; i < m; i++) // заполнение матрицы произвольными числами
{
    for (int j = 0; j < n; j++)
    {
        matrix[i,j] = rnd.Next(0,50);
    }
}

Console.WriteLine();
Console.WriteLine("Сгенерированная матрица");
Console.WriteLine();
for (int i = 0; i < m; i++) // вывод сгенерированной матрицы
{
    for (int j = 0; j < n; j++)
    {
        Console.Write($"{matrix[i,j]} ");
    }
    Console.WriteLine();
}

int[] array = new int[n];
for (int i = 0; i < m; i++) // заполнение массива максимальными элементами столбца 
{
    for (int j = 0; j < n; j++)
    {
        if (matrix[i, j] > array[j])
        {
            array[j] = matrix[i, j];
        }
    }
}

Console.WriteLine();
Console.WriteLine($"Массив максимальных элементов столбцов матрицы: ");
foreach (int i in array) // вывод заполненного массива
{
    Console.Write($"{i}, ");
}
Console.ReadKey();
