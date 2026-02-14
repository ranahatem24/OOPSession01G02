using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession01G02
{
    internal class Student
    {
       // string? _Name;//Filed By Default Is Private
       public int Age { get; set; } 
       public string? Name { get; set; }
        //----------------------
        #region Constructor
        public Student(string _Name, int _Age)
        {
            Name = _Name;
            Age = _Age;
        }
        //----------------
        public Student(int _Age):this("Rana",_Age)
        {
            //Name = "Rana";
            //Age = _Age;

        }
        //--------------
        public Student():this("Rana",24)
        {
            //Name = "Rana";
            //Age = 24;
        }
        #endregion
        #region Methods
        //Object Member
        public void Introduce()
        {
            Console.WriteLine($"Hello:{Name}:Age,{Age}");
        }
        //-----------------
        //Object Member
        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }
        //----------
        //Class Member 
        public static void WelcomeMessage()
        {
            Console.WriteLine("Welcome To The Stuent Management System");
        }
        #endregion



    }
}
