using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication4.Model;
using AvaloniaApplication4.Model;

namespace AvaloniaApplication4.Persistance
{
    public interface IDataAccess
    {
        Task Save(string path, Person onePeople);
        Task<Person> Load(string path);
    }
}
