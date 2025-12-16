using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication4.Model;

namespace AvaloniaApplication4.Model
{
    public class PersonEventArgs
    {
        public Person person { get; private set; }
        public PersonEventArgs(Person person)
        {
            this.person = person;
        }
    }
}