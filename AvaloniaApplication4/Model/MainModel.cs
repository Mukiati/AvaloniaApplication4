using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication4.Persistance;
using AvaloniaApplication4.ViewModels;
using AvaloniaApplication4.Model;


namespace AvaloniaApplication4.Model
{
    public class MainModel
    {
        public event EventHandler<PersonEventArgs> PersonAdded;

        public Person person;

        private IDataAccess _dataAccess = new TextDataAccess();

        public MainModel(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task Load(string path)
        {
            Person newPerson = await _dataAccess.Load(path);
            person = newPerson;
            PersonAdded.Invoke(this, new PersonEventArgs(newPerson));
        }

        public async Task Save(string path)
        {
            await _dataAccess.Save(path, person);
        }
    }
}