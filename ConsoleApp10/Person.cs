using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ConsoleApp10
{
    internal class Person
    {
        private string name;
        private int age;

        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public string Name
        {
            get { return name; }
            set {  name = value; }
        }

        public void DisplayInfo() => Console.WriteLine($"Ad:{Name},Age:{age}");
    }
    class Student : Person
    {
        private int Grade
        {
            get { return Grade;}
            set { Grade = value; }
        }

        public void Study() => Console.WriteLine("Student is studying");
    }

    class Teacher : Person
    {
        private int Subject
        {
            get { return Subject;}
            set { Subject = value; }
        }

        public void Teach() => Console.WriteLine("Teacher is teaching");

    }
}
