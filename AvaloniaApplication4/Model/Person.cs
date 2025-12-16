using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4.Model
{
    public class Person
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int PhoneNum { get; set; }
        public Person(string name, string email, int age, string gender, int phonenm)
        {
            Name = name;
            Email = email;
            Age = age;
            Gender = gender;
            PhoneNum = phonenm;
        }

        public override string ToString()
        {
            return $"{Name};{Email};{Age};{Gender};{PhoneNum}";
        }
    }
}
