using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeClass
{
    public class Student
    {
        private string name;
        int age;
        double averageGrade;

        public Student(string n, int a, double g)
        {
            name = n;
            age = a;
            averageGrade = g;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}, Средний балл: {averageGrade}");
        }
    }
}
