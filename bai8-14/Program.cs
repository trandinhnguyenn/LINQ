using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }
}
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        List<Student> students = new List<Student>()
        {
            new Student{Id = 1, Name ="An", Score = 8},
            new Student{Id = 2, Name ="Binh", Score = 6},
            new Student{Id = 3, Name ="Chi", Score = 9},
            new Student{Id = 4, Name ="Dung", Score = 7},
        };
        Console.WriteLine("Sinh vien dat loai gioi la: ");
        var gioi = students.Where(s => s.Score > 8).ToList();
        foreach (var sv in gioi)
        {
            Console.WriteLine($"ID: {sv.Id}, Name: {sv.Name}, Diem: {sv.Score}");
        }
        Console.WriteLine();
        Console.WriteLine("Danh sach sinh vien (chi lay ten)");
        var Names = students.Select(s => s.Name).ToList();
        Console.WriteLine(string.Join(" ", Names));
        Console.WriteLine();
        Console.WriteLine("Sap xep sinh vien theo diem giam dan:");
        var sapxep = students.OrderByDescending(s => s.Score).ToList();
        foreach(var sv in sapxep)
        {
            Console.WriteLine($"Sinh vien: {sv.Name}, Diem: {sv.Score}");
        }
        Console.WriteLine();
        Console.WriteLine("Sinh vien co diem cao nhat la: ");
        var thebest = students.OrderByDescending(s=>s.Score).FirstOrDefault();
        if (thebest != null)
        {
            Console.WriteLine($"Sinh vien {thebest.Name}, Diem: {thebest.Score}");
        }
        Console.WriteLine();
        Console.WriteLine("So sinh vien co diem tren 7 la: ");
        int pass7 = students.Count(s=>s.Score > 7);
        Console.WriteLine($"{pass7} nguoi");
        Console.WriteLine();
        Console.WriteLine("Sinh vien dau tien co diem tren 7 la: ");
        var first7 = students.FirstOrDefault(s => s.Score > 7);
        if (first7 != null)
        {
            Console.WriteLine($"Sinh vien: {first7.Name} ({first7.Score} diem)");
        }
        Console.WriteLine();
        Console.WriteLine("Kiem tra co sinh vien rot khong");
        bool svrot = students.Any(s => s.Score < 5);
        if (svrot)
        {
            Console.WriteLine("Co sinh vien rot");
        }
        else
        {
            Console.WriteLine("Khong co sinh vien rot");
        }


    }
}