using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CityLirarayProjectG02.Models;

namespace CityLirarayProjectG02.Contracts
{
    /// <summary>
    /// Contract For Borrowable Items.Methods Throw InvalidOperationException On Failure
    /// </summary>
    public interface IBorrowable
    {
        void Borrow(Member member, int loanDays = 14);
        decimal Return();
        bool IsAvailable();
    }
}
