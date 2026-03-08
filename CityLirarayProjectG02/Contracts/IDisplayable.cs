using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityLirarayProjectG02.Contracts
{
    /// <summary>
    /// Contract For Objects That Can Be Formatted For Display
    /// Models Return Formatted Strings;Persentation Layer Handle Output
    /// </summary>
    public interface IDisplayable
    {
        string ToDisplayString();
    }
}
