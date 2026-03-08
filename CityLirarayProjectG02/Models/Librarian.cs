using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityLirarayProjectG02.Models
{
    public class Librarian : LibraryUser
    {
        public Librarian(string libraraianId, decimal salary, DateOnly hireDate, string name, string phone):base(name, phone)
        {
            LibraraianId = libraraianId;
            Salary = salary;
            HireDate = hireDate;
        }

        public string LibraraianId { get; private set; }
        public decimal Salary { get; private set; }
        public DateOnly HireDate { get; private set; }

        public override string ToDisplayString() =>
            $@"ID:   {LibraraianId}
             Name:   {Name}
             Phone:   {Phone}
             Salary:  {Salary:C}
             Hired:    {HireDate:dd/MM/yyyy}";
      
    }
}
