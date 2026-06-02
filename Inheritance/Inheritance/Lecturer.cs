using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Lecturer : Person
    {
        private string lecturerId;
        private string mataKuliah;

        public string LecturerId
        {
            get { return lecturerId; }
            set { lecturerId = value;}
        }
        public string MataKuliah
        {
            get { return mataKuliah;}
            set { mataKuliah = value;}
        }

        public override void DisplayPerson()
        {
            Console.WriteLine("Name         : " + name);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Lecturer ID  : " + lecturerId);
            Console.WriteLine("Mata Kuliah  : " + mataKuliah);
        }

        public Lecturer(string name, int age, string lecturerId, string mataKuliah) : base(name, age)
        {
            this.lecturerId=lecturerId;
            this.mataKuliah=mataKuliah;
        }
    }
}
