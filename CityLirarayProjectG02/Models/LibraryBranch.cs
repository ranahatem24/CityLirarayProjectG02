using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CityLirarayProjectG02.Contracts;
using CityLirarayProjectG02.StringExtensions;

namespace CityLirarayProjectG02.Models
{
    public class LibraryBranch : IDisplayable
    {
        public string BranchId { get; private set; }
        public string BranchName { get; private set; }
        public string Address { get; private set; }
        public string OpeningHours { get; private set; }
        public string Phone { get; private set; }
        public Librarian Manager { get; private set; }
        private readonly List<BookCopy> _copies = new();
        private readonly List<Member> _members = new();

       
        public IReadOnlyList<BookCopy> Copies => _copies;
        public IReadOnlyList<Member> Members => _members;
        public IReadOnlyList<LibraryUser> Users
        {
            get
            {
                List<LibraryUser> users = new();
                users.Add(Manager);
                for (int i = 0; i < _members.Count; i++)
                {
                    users.Add(_members[i]);
                    
                }
                return users;
            }
        }

        public LibraryBranch(string branchId, string branchName, string address, string openingHours, Librarian manager, string phone)
        {
            BranchId = branchId;
            BranchName = branchName;
            Address = address;
            OpeningHours = openingHours;
            Manager = manager;
            Phone = phone;
        }

        public Member RegisterMember(string name, string phone)
        {
            var member = new Member(name, phone);
            _members.Add(member);
            return member;
        }
        public Member RegisterMember(string name,DateOnly? dob, string? email, string phone,DateOnly membershipdate)
        {
            var member = new Member(name,dob,email, phone,membershipdate);
            _members.Add(member);
            return member;
        }
         public Member FindMember(string membershipId)
        {
            string Normalized = membershipId.NormalizeID();
            for (int i = 0; i <_members.Count; i++)
            {
                if (_members[i].MemberShipId==Normalized)
                {
                    return _members[i];
                }
            }
            throw new InvalidOperationException("Member Not Found");
        }
       
        public void AddBookCopy(BookCopy copy)
        {
            _copies.Add(copy);
        }
        public BookCopy FindCopy(string copyId)
        {
            string Normalized = copyId.NormalizeID();
            for (int i = 0; i <_copies.Count; i++)
            {
                if (_copies[i].CopyId == Normalized)
                {
                    return _copies[i];
                }

            }
            throw new InvalidOperationException("Book Copy Not Found.");

        }
        public List<BookCopy> GetAvailableCopies()
        {
            List<BookCopy> AvailableCopies = new();
            for (int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].IsAvailable())
                {
                    AvailableCopies.Add(_copies[i]);
                }
            }
            return AvailableCopies;
        }
        public  string ToDisplayString() =>
           $@"ID:   {BranchId}
             Name:   {BranchName}
            Address:{Address}
             Phone:   {Phone}
             OpeningHours:  {OpeningHours}
             Manager:    {Manager.Name}
             TotalMembers:{_members.Count}
             Total Book Copies:{_copies.Count}";
    }
}
