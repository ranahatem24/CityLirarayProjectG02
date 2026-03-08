using CityLirarayProjectG02.Contracts;

namespace CityLirarayProjectG02.Models
{
    public class BorrowTransaction:IDisplayable
    {
        private static int _Counter = 1000;
        private const decimal FinePerDay = 10m;
        private const string DateFormat = "dd/MM/yyyy";

        public BorrowTransaction( Member member, BookCopy bookCopy, int loanDays)
        {
            TransactionId = ++_Counter;
            Member = member;
            BookCopy = bookCopy;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(loanDays));
            ReturnDate = null;
        }

        public int TransactionId { get; private set; }
        public Member Member { get; private set; }
        public BookCopy BookCopy { get; private set; }
        public DateOnly BorrowDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly? ReturnDate { get; private set; }
        public bool IsReturned() => ReturnDate.HasValue;
        public void MarkReturned(DateOnly returndate) => ReturnDate = returndate;
        public decimal CalculateFine()
        {
            DateOnly effective = ReturnDate ?? DateOnly.FromDateTime(DateTime.Today);
            int OverDueDays = effective.DayNumber - DueDate.DayNumber;
            return OverDueDays > 0 ? OverDueDays * FinePerDay : 0;
        }
        public decimal CalculateFine( DateOnly returnDate)
        {
           
            int OverDueDays = returnDate.DayNumber - DueDate.DayNumber;
            return OverDueDays > 0 ? OverDueDays * FinePerDay : 0;
        }

        public string ToDisplayString()
        {
            string status = ReturnDate.HasValue ? "Returned" : "Active";
            decimal Fine = CalculateFine();
            string returnInfo = ReturnDate.HasValue ? ReturnDate.Value.ToString(DateFormat)
                : "Not Returned Yet";
            string FineLine = Fine > 0 ? $"{Fine:F2}EGp" : "None";
            return $@"Transaction:{TransactionId}
                     Book:{BookCopy.Book.Title}
                     CopyId:{BookCopy.CopyId}
                     Borrowed:{BorrowDate.ToString(DateFormat)}
                     Due:{DueDate.ToString(DateFormat)}
                      Returned:{returnInfo}
                      Status:{status}
                     Fine :{FineLine}";

        }
    }
}