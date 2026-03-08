using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityLirarayProjectG02.StringExtensions
{
    internal static  class StringExtensions
    {
        public static string NormalizeID(this string Value)
        {
            return Value?.Trim().ToUpperInvariant() ?? string.Empty;
        }
      ///<summary>
      ///Check If A String  Is Valid Email By Verfying It  Contains '@' And '0'
      ///Example :"rana@gmail.com => IsValidEmail()=> True
      ///</summary>
      public static bool IsValidEmail(this string Value)
        {
            if (string.IsNullOrWhiteSpace(Value))
                return false;
            bool HasAt = false;
            bool HasDot = false;
            for(int i=0;i<Value.Length;i++)
            {
                if (Value[i] == '@')
                    HasAt = true;
                if (Value[i] == '.')
                    HasDot = true;
            }
            return HasAt && HasDot;
        }
        ///<summary>
        ///Checks If A String Contains At Least one Digit  Character
        ///Example Copy01.ConstaintsDigit()=>True;
        ///</summary>
        ///
        public static bool ContainsDigit( this  string Value)
        {
            if (string.IsNullOrWhiteSpace(Value))
                return false;
            for (int i = 0; i < Value.Length; i++)
            {
                if (char.IsDigit(Value[i]))
                    return true;
            }
            return false;
        }



    }
}
