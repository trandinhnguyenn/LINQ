using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Nhap day so");
        string input = Console.ReadLine();
        List<int> numbers = input.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        int evenCount = numbers.Count(n => n % 2 == 0);
        Console.WriteLine($"Co tat ca {evenCount} so chan");
    }
}