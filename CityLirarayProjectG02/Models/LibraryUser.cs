using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CityLirarayProjectG02.Contracts;

namespace CityLirarayProjectG02.Models
{
    public abstract class LibraryUser : IDisplayable
    {
        protected LibraryUser(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public string Name { get;  protected set; }
        public string Phone { get; protected set; }
        public abstract string ToDisplayString();
       
    }
}
