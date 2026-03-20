using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Nhap day so de tinh binh phuong");
        string input = Console.ReadLine();
        List<int> numbers = input.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        List<int> binhphuong = numbers.Select(n => n*n).ToList();
        Console.WriteLine("Day so sau khi binh phuong la: ");
        Console.WriteLine(string.Join(" ", binhphuong));
    }
}