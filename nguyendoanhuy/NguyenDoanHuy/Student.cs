using System;
using System.Collections.Generic;
using System.Text;

namespace NguyenDoanHuy
{
    internal class Student
    {
        private int ID;
        private string Name;
        private int AGE;
        public int id { get => ID; set => ID = value; }
        public string name { get => Name; set => Name = value; }
        public int age { get => AGE; set => AGE = value; }
        public Student()
        {

        }
        public Student(int ID,string Name,int AGE)
        {
            this.ID = id;
            this.Name = name;
            this.AGE = age;
        }
        public void Nhap()
        {
            Console.WriteLine("Nhap ID student:");
            id= int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap ten student:");
            name =Console.ReadLine();
            Console.WriteLine("Nhap tuoi student:");
            age = int.Parse(Console.ReadLine());
        }
        public void Xuat()
        {
            Console.WriteLine("ID:{0} HoTen:{1} Tuoi:{2}", this.id, this.name, this.age);
        }

    }
}
