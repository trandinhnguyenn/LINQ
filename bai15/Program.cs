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
        List<int> daykotrung = dayso.Distinct().ToList();
        Console.WriteLine("Day so sau khi loai bo so trung lap la:");
        Console.WriteLine(string.Join(" ", daykotrung));
    }
}