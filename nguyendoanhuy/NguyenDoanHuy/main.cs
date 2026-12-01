using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace NguyenDoanHuy
{
    internal class main
    {
        static void Main(string[] args)
        {
            List<Student> student = new List<Student>();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Thong tin hoc sinh {i + 1}:");
                Student sv = new Student();
                sv.Nhap();
                student.Add(sv);
            }

            // Cau 1:
            var xuatds = student.Select(sv => sv);
            Console.WriteLine("DANH SACH HOC SINH:");
            foreach (Student sv in xuatds)
            {
                sv.Xuat();
            }

            // Cau 2:
            Console.WriteLine("Danh sach hoc sinh co tuoi tu 15 den 18:");
            var ketqua = student.Where(sv => sv.age >= 15 && sv.age <= 18);
            foreach (Student sv in ketqua)
            {
                sv.Xuat();
            }

            // Cau 3:
            Console.WriteLine("Danh sach hoc sinh co ten bat dau bang chu 'A':");
            var SVTenA = student.Where(sv => sv.name != null && sv.name.StartsWith("A"));
            foreach (Student sv in SVTenA)
            {
                sv.Xuat();
            }

            // Cau 4:
            var TongTuoi = student.Sum(sv => sv.age);
            Console.WriteLine($"Tong tuoi tat ca hoc sinh:{TongTuoi}");

            // Cau 5:
            var TuoiLonNhat = student.Max(sv => sv.age);
            Console.WriteLine("Hoc sinh co tuoi lon nhat:");
            var svTuoiLonNhat = student.Where(sv => sv.age == TuoiLonNhat);
            foreach (Student sv in svTuoiLonNhat)
            {
                sv.Xuat();
            }

            // Cau 6:
            var SapXep = student.OrderBy(sv => sv.age);
            Console.WriteLine("Danh sach hoc sinh sau khi sap xep:");
            foreach (Student sv in SapXep)
            {
                sv.Xuat();
            }
        }
    }
}