using System;
using System.Collections.Generic;
using System.Linq;
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Tran Dinh Nguyen - 2415053122225");
        Console.WriteLine("Tinh diem trung binh sinh vien");
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };
        double dtb = students.Average(s => s.Score);
        Console.WriteLine($"\nDiem trung binh cua tat ca sinh vien la: {dtb}");
    }
}