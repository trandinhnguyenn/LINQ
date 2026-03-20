using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Nhap cac so nguyen");
        string input = Console.ReadLine();
        List<int> numbers = input.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        List<int> sortednumbers = numbers.OrderBy(n=>n).ToList();
        Console.WriteLine("Danh sach sau khi sap xep tawng dan: ");
        Console.WriteLine(String.Join(" ",sortednumbers));
    }
}