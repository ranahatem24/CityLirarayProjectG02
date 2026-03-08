using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CityLirarayProjectG02.Contracts;
using CityLirarayProjectG02.Models.Enum;

namespace CityLirarayProjectG02.Models
{
    public class BookCopy : IBorrowable, IDisplayable
    {
       

        public string CopyId { get; private set; }
        public string Condition { get; private set; }
        public Book Book { get; private set; }
        public CopyStatus Status { get; private set; }

        
        public BorrowTransaction? ActiveTransaction { get; private set; }
        public BookCopy(string copyId, string condition, Book book)
        {
            CopyId = copyId;
            Condition = condition;
            Book = book;
            Status = CopyStatus.Available;
        }

        public void Borrow(Member member, int loanDays = 14)
        {
            if (!IsAvailable())
                throw new InvalidOperationException($"Copy:{CopyId} Is Not Available::(Status:{Status}");

            Status = CopyStatus.Borrowed;
            ActiveTransaction = new BorrowTransaction(member, this, loanDays);
            member.AddTransatction(ActiveTransaction);

        }

        public bool IsAvailable() => Status == CopyStatus.Available;
       

        public decimal Return()
        {
            if(ActiveTransaction==null)
            {
                throw new InvalidOperationException("No Active Transactions For This Copy");
            }
            if(Status!=CopyStatus.Borrowed)
            {
                throw new InvalidOperationException($"Copy:{CopyId} Is Not Currently Borrowed");
            }
            ActiveTransaction.MarkReturned(DateOnly.FromDateTime(DateTime.Today));
            decimal Fine = ActiveTransaction.CalculateFine();
            Status = CopyStatus.Available;
            ActiveTransaction = null;
            return Fine;

        }

        public string ToDisplayString()
        {
            string Available = IsAvailable() ? "Available" : $"{Status}";
            return $"Copy[{CopyId}]::{Book.Title}|Condition:{Condition}|{Available}";
        }
    }
}
