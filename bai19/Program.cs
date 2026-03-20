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
        List<int> dayso = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        var xh = dayso.GroupBy(n => n).OrderByDescending(g => g.Count()).FirstOrDefault();
        Console.WriteLine($"So xuat hien nhieu nhat la {xh.Key}");
    }
}