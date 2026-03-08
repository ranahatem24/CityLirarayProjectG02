using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityLirarayProjectG02.Models
{
    public class Member : LibraryUser
    {
        private static int _Counter = 1;
        public string MemberShipId { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }
        public string? Email { get; private set; }
        public DateOnly MemberShipDate { get; private set; }
        private readonly List<BorrowTransaction> _transactions = new List<BorrowTransaction>();

        public Member(string name, DateOnly? dateOfBirth, string? email, string phone, DateOnly memberShipDate)
            :base(name, phone)
        {
            MemberShipId = $"Mem:{_Counter:D3}";
            _Counter++;
            DateOfBirth = dateOfBirth;
            Email = email;
            MemberShipDate = memberShipDate;
        }
        public Member(string name, string phone):this(name, null,null,phone,DateOnly.FromDateTime(DateTime.Today))
        {

        }

        public IReadOnlyList<BorrowTransaction> Transactions => _transactions;

        public void AddTransatction(BorrowTransaction T) => _transactions.Add(T);

        public override string ToDisplayString() =>
            $@"ID:   {MemberShipId}
             Name:   {Name}
             Phone:   {Phone}
             Joined:  {MemberShipDate:dd/MM/yyyy}
             Borrows:    {Transactions.Count}";

        public string GetHistoryDisplayString()
        {
            if(Transactions.Count==0)
            {
                return "No Transactions Found";
            }
            var SB = new StringBuilder();
            for (int i = 0; i < Transactions.Count; i++)
            {
                if(i>0)
                {
                    SB.AppendLine();

                }
                SB.Append(Transactions[i].ToDisplayString());
            }
            return SB.ToString();
        }
    }
}
