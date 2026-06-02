using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Student : Person
    {
        private string studentId;
        private string studentMail;

        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }
        public string StudentMail
        {
            get { return studentMail; }
            set { studentMail = value; }
        }

        public override void DisplayPerson()
        {
            Console.WriteLine("Name         : " + name);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Mail : " + studentMail);
        }

        public Student(string name, int age, string studentId, string studentMail) : base(name, age)
        {
            this.StudentId = studentId;
            this.StudentMail = studentMail;
        }
    }
}
