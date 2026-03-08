using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CityLirarayProjectG02.Contracts;

namespace CityLirarayProjectG02.Models
{
    public class Book : IDisplayable
    {
        

        public string ISBN { get; private set; }
        public string Title { get; private set; }
        public string AutherName { get; private set; }
        public string Category { get; private set; }
         public int PublicationYear { get; private set; }

        public Book(string iSBN, string title):this(iSBN, title,"UnKnown","General",0)
        {
            ISBN = iSBN;
            Title = title;
        }

        public Book(string iSBN, string title, string autherName, string category, int publicationYear)
        {
            ISBN = iSBN;
            Title = title;
            AutherName = autherName;
            Category = category;
            PublicationYear = publicationYear;
        }


        public string ToDisplayString() => $"[{ISBN}]\"{Title}\" by {AutherName}({PublicationYear})";
       
    }
}
