using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Nhap day so:");
        string input = Console.ReadLine();
        List<int> dayso = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        bool dayhon10 = dayso.Any(n => n > 10);
        if (dayhon10)
            Console.WriteLine("Co so lon hon 10 trong day so");
        else
            Console.WriteLine("khong co so nao lon hon 10");
        
    }
}