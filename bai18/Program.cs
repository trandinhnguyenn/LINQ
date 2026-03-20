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
        
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };
        Console.WriteLine("Nhom sinh vien theo cac loai");
        string phanloai(double score)
        {
            if (score >= 8) return "Gioi";
            if (score >= 6) return "Kha";
            return "Trung binh";
        }
        var pl = students.GroupBy(s => phanloai(s.Score));
        foreach (var group in pl)
        {
            Console.WriteLine($"\n[ Nhóm {group.Key} ] - Có {group.Count()} sinh viên:");

            foreach (var student in group)
            {
                Console.WriteLine($"  - {student.Name} ({student.Score} điểm)");
            }
        }
    }
}