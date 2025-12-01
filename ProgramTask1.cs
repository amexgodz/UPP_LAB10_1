namespace DAY_10
{
    class Program
{
    static void Main()
    {
        Console.WriteLine("Введите количество строк и столбцов");
        string input = Console.ReadLine();

        string[] razz = input.Split(new char[] { ' ', ',', ';', '-', ':' }, StringSplitOptions.RemoveEmptyEntries);

        int nrow = int.Parse(razz[0]);
        int ncolumn = int.Parse(razz[1]);
        int totalCount = nrow * ncolumn; 

        Console.WriteLine($"\nСоздаем массивы размером {nrow}x{ncolumn} (всего {totalCount} элементов)...");


        Person[] oneD = new Person[totalCount];
        for (int i = 0; i < totalCount; i++)
        {
            oneD[i] = new Person(); 
        }

        Person[,] twoD = new Person[nrow, ncolumn];
        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                twoD[i, j] = new Person();
            }
        }

        Person[][] jagged = new Person[nrow][];
        for (int i = 0; i < nrow; i++)
        {
            jagged[i] = new Person[ncolumn]; 
            for (int j = 0; j < ncolumn; j++)
            {
                jagged[i][j] = new Person();
            }
        }

        string tempName = "TestName"; 


        //хоть какая то разница в задержках видна если по 5к строк и столбцов втопить
        //больше 5-7к не ебашь, а то долго грузит
        int start1 = Environment.TickCount; 
        
        for (int i = 0; i < totalCount; i++)
        {
            oneD[i].NameA = tempName; 
        }
        
        int end1 = Environment.TickCount; 
        int time1 = end1 - start1; 

        int start2 = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                twoD[i, j].NameA = tempName;
            }
        }

        int end2 = Environment.TickCount;
        int time2 = end2 - start2;

        int start3 = Environment.TickCount;

        for (int i = 0; i < nrow; i++)
        {
            for (int j = 0; j < ncolumn; j++)
            {
                jagged[i][j].NameA = tempName;
            }
        }

        int end3 = Environment.TickCount;
        int time3 = end3 - start3;

        Console.WriteLine("\n---------------- тесты йоу ----------------");
        Console.WriteLine($"Строк: {nrow}, Столбцов: {ncolumn}");
        Console.WriteLine("Время смены Name:");
        Console.WriteLine($"Одномерный массив: {time1} мс");
        Console.WriteLine($"Двумерный прямоугольный: {time2} мс");
        Console.WriteLine($"Двумерный ступенчатый: {time3} мс");
        
    }
}
}