using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main()
    {
        Console.WriteLine("Tran Dinh Nguyen - MSSV: 2415053122225\n");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        Console.WriteLine("Danh sach ban dau: " + string.Join(", ", numbers));
        List<int> result = numbers.Where(n => n > 5).ToList();
        Console.WriteLine("-> Cac so lon hon 5 la: " + string.Join(", ", result));
    }
}