using System;
using System.Collections.Generic;
using System.Linq;
public class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Nhap cac so nguyen");
        string input = Console.ReadLine();
        List<int> numbers = input.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        List<int> daygiam = numbers.OrderByDescending(n => n).ToList();
        Console.WriteLine("Day so giam dan la: ");
        Console.WriteLine(string.Join(" ", daygiam));
    }
}