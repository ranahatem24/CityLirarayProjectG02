using System;
using CityLirarayProjectG02.Models;

namespace CityLirarayProjectG02.DataSeeding
{
    public static class DataSeeder
    {
        public static LibraryBranch Seed()
        {
            // ── Librarian (Manager) ─────────────────────────────
            Librarian manager = new Librarian(
                "LIB-01",
                8500m,
                new DateOnly(2019, 3, 15),
                "Sara Ahmed",
                "01012345678"
            );

            // ── Library Branch ──────────────────────────────────
            LibraryBranch branch = new LibraryBranch(
                "BR-01",
                "City Library — Nasr City Branch",
                "15 Nasr Road, Nasr City, Cairo",
                "Sat–Thu: 09:00 AM – 09:00 PM",
                manager,
                "01012345678"
            );

            // ── Members ─────────────────────────────────────────
            branch.RegisterMember(
                "Ahmed Kamal",
                new DateOnly(1998, 5, 10),
                "ahmed@email.com",
                "01098765432",
                new DateOnly(2023, 1, 20)
            );

            branch.RegisterMember(
                "Nour Hassan",
                new DateOnly(2001, 8, 22),
                "nour@email.com",
                "01155556677",
                new DateOnly(2024, 3, 5)
            );

            branch.RegisterMember("Omar Samir", "01234567890");

            // ── Books ───────────────────────────────────────────
            Book b1 = new Book(
                "978-0-13-468599-1",
                "Clean Code",
                "Robert C. Martin",
                "Software Engineering",
                2008
            );

            Book b2 = new Book(
                "978-0-13-235088-4",
                "The Pragmatic Programmer",
                "David Thomas",
                "Software Engineering",
                1999
            );

            Book b3 = new Book(
                "978-0-06-112008-4",
                "To Kill a Mockingbird"
            );

            // ── Book Copies ─────────────────────────────────────
            BookCopy c1 = new BookCopy("COPY-001", "Good", b1);
            BookCopy c2 = new BookCopy("COPY-002", "Fair", b1);
            BookCopy c3 = new BookCopy("COPY-003", "Excellent", b2);
            BookCopy c4 = new BookCopy("COPY-004", "Good", b3);

            branch.AddBookCopy(c1);
            branch.AddBookCopy(c2);
            branch.AddBookCopy(c3);
            branch.AddBookCopy(c4);

            return branch;
        }
    }
}