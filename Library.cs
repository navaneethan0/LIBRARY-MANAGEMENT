
public class Library
{
    private List<Book> books;
    private List<Member> members;
    private List<Transaction> transactions;

    public Library()
    {
        books = new List<Book>();
        members = new List<Member>();
        transactions = new List<Transaction>();
    }


    public bool AddBook(string isbn, string title, string author, Genre genre, int totalCopies)
    {
        Book? existingBook = books.Find(b => b.ISBN == isbn);
        if (existingBook != null) return false;

        Book newBook = new Book(isbn, title, author, genre, totalCopies);
        books.Add(newBook);
        return true;
    }

    public void ViewAllBooks()
    {
        if (books.Count == 0) { Console.WriteLine("\n  📚 No books in the library yet."); return; }

        Console.WriteLine("\n  📚 ALL BOOKS IN LIBRARY");
        Console.WriteLine(Book.GetTableHeader());
        foreach (Book book in books) Console.WriteLine(book.ToString());
        Console.WriteLine(Book.GetTableFooter());
        Console.WriteLine($"  Total Books: {books.Count}");
    }

    public void SearchBook(string searchTerm)
    {
        string lowerSearch = searchTerm.ToLower();
        List<Book> results = books.FindAll(b =>
            b.Title.ToLower().Contains(lowerSearch) ||
            b.Author.ToLower().Contains(lowerSearch) ||
            b.ISBN.ToLower().Contains(lowerSearch));

        if (results.Count == 0) { Console.WriteLine($"\n  🔍 No books found matching '{searchTerm}'."); return; }

        Console.WriteLine($"\n  🔍 SEARCH RESULTS ({results.Count} found)");
        Console.WriteLine(Book.GetTableHeader());
        foreach (Book book in results) Console.WriteLine(book.ToString());
        Console.WriteLine(Book.GetTableFooter());
    }

    public string RemoveBook(string isbn)
    {
        Book? book = books.Find(b => b.ISBN == isbn);
        if (book == null) return "Book not found with this ISBN.";
        if (book.AvailableCopies != book.TotalCopies)
            return $"Cannot remove! {book.TotalCopies - book.AvailableCopies} copies are still issued.";

        books.Remove(book);
        return $"Book '{book.Title}' removed successfully.";
    }

    public string UpdateBook(string isbn, string newTitle, string newAuthor, Genre newGenre, int newTotalCopies)
    {
        Book? book = books.Find(b => b.ISBN == isbn);
        if (book == null) return "Book not found with this ISBN.";

        int issuedCopies = book.TotalCopies - book.AvailableCopies;
        if (newTotalCopies < issuedCopies)
            return $"Cannot reduce copies below {issuedCopies} (currently issued).";

        book.Title = newTitle;
        book.Author = newAuthor;
        book.Genre = newGenre;
        book.AvailableCopies = newTotalCopies - issuedCopies;
        book.TotalCopies = newTotalCopies;
        return $"Book '{book.Title}' updated successfully.";
    }


    public Member RegisterMember(string name, string phone)
    {
        Member newMember = new Member(name, phone);
        members.Add(newMember);
        return newMember;
    }

    public void ViewAllMembers()
    {
        if (members.Count == 0) { Console.WriteLine("\n  👥 No members registered yet."); return; }

        Console.WriteLine("\n  👥 ALL REGISTERED MEMBERS");
        Console.WriteLine(Member.GetTableHeader());
        foreach (Member member in members) Console.WriteLine(member.ToString());
        Console.WriteLine(Member.GetTableFooter());
        Console.WriteLine($"  Total Members: {members.Count}");
    }

    public void SearchMember(string searchTerm)
    {
        string lowerSearch = searchTerm.ToLower();
        List<Member> results = members.FindAll(m =>
            m.Name.ToLower().Contains(lowerSearch) ||
            m.MemberId.ToLower().Contains(lowerSearch));

        if (results.Count == 0) { Console.WriteLine($"\n  🔍 No members found matching '{searchTerm}'."); return; }

        Console.WriteLine($"\n  🔍 MEMBER SEARCH RESULTS ({results.Count} found)");
        Console.WriteLine(Member.GetTableHeader());
        foreach (Member member in results) Console.WriteLine(member.ToString());
        Console.WriteLine(Member.GetTableFooter());
    }


    public string IssueBook(string memberId, string isbn)
    {
        Member? member = members.Find(m => m.MemberId == memberId);
        if (member == null) return "Member not found. Please check the Member ID.";

        Book? book = books.Find(b => b.ISBN == isbn);
        if (book == null) return "Book not found. Please check the ISBN.";

        if (book.AvailableCopies <= 0)
            return "No copies available. All copies are currently issued.";

        List<Transaction> activeLoans = transactions.FindAll(t =>
            t.MemberId == memberId && t.IsActive);
        if (activeLoans.Count >= 3)
            return "Member already has 3 books. Return a book first.";

        Transaction? duplicate = transactions.Find(t =>
            t.MemberId == memberId && t.ISBN == isbn && t.IsActive);
        if (duplicate != null)
            return "This book is already issued to this member.";

        Transaction newTransaction = new Transaction(memberId, isbn);
        transactions.Add(newTransaction);
        book.AvailableCopies--;

        return $"Book '{book.Title}' issued to {member.Name}!\n" +
               $"   📅 Due Date: {newTransaction.GetDueDate():dd-MM-yyyy}";
    }


    public string ReturnBook(string memberId, string isbn)
    {
        Transaction? transaction = transactions.Find(t =>
            t.MemberId == memberId && t.ISBN == isbn && t.IsActive);

        if (transaction == null)
            return "No active issue found for this member and book.";

        Book? book = books.Find(b => b.ISBN == isbn);
        decimal fine = transaction.ReturnBook();
        if (book != null) book.AvailableCopies++;

        string message = "Book returned successfully!";
        if (fine > 0)
        {
            TimeSpan duration = transaction.ReturnDate!.Value - transaction.IssueDate;
            int overdueDays = duration.Days - Transaction.ALLOWED_DAYS;
            message += $"\n   ⚠️  OVERDUE by {overdueDays} day(s)\n   💰 Fine: ₹{fine}";
        }
        else
        {
            message += "\n   Returned on time. No fine!";
        }
        return message;
    }


    public void ViewIssuedBooks()
    {
        List<Transaction> issued = transactions.FindAll(t => t.IsActive);
        if (issued.Count == 0) { Console.WriteLine("\n  📋 No books are currently issued."); return; }

        Console.WriteLine($"\n  📋 CURRENTLY ISSUED BOOKS ({issued.Count})");
        Console.WriteLine(Transaction.GetTableHeader());
        foreach (Transaction t in issued) Console.WriteLine(t.ToString());
        Console.WriteLine(Transaction.GetTableFooter());
    }

    public void ViewOverdueBooks()
    {
        List<Transaction> overdue = transactions.FindAll(t => t.IsOverdue());
        if (overdue.Count == 0) { Console.WriteLine("\n  No overdue books! Everything is on time."); return; }

        Console.WriteLine($"\n  ⚠️  OVERDUE BOOKS ({overdue.Count})");
        Console.WriteLine(Transaction.GetTableHeader());
        foreach (Transaction t in overdue)
        {
            int overdueDays = (DateTime.Now - t.IssueDate).Days - Transaction.ALLOWED_DAYS;
            decimal currentFine = overdueDays * Transaction.FINE_PER_DAY;
            Console.WriteLine(t.ToString());
            Console.WriteLine($"     ↳ Overdue by {overdueDays} day(s) | Current fine: ₹{currentFine}");
        }
        Console.WriteLine(Transaction.GetTableFooter());
    }

    public void ViewMemberHistory(string memberId)
    {
        Member? member = members.Find(m => m.MemberId == memberId);
        if (member == null) { Console.WriteLine("\n  Member not found."); return; }

        List<Transaction> history = transactions.FindAll(t => t.MemberId == memberId);
        if (history.Count == 0) { Console.WriteLine($"\n  📋 No borrowing history for {member.Name}."); return; }

        Console.WriteLine($"\n  📋 BORROWING HISTORY FOR: {member.Name} ({memberId})");
        Console.WriteLine(Transaction.GetTableHeader());
        foreach (Transaction t in history) Console.WriteLine(t.ToString());
        Console.WriteLine(Transaction.GetTableFooter());

        int currentlyBorrowed = history.FindAll(t => t.IsActive).Count;
        decimal totalFines = 0;
        foreach (Transaction t in history) totalFines += t.Fine;
        Console.WriteLine($"\n  📊 Summary: Borrowed {history.Count} book(s) | " +
                          $"Currently holding {currentlyBorrowed} | Total fines: ₹{totalFines}");
    }

    public void ViewTopBorrowedBooks()
    {
        if (transactions.Count == 0) { Console.WriteLine("\n  📊 No borrowing data yet."); return; }

        Console.WriteLine("\n  📊 TOP BORROWED BOOKS");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"  {"Rank".PadRight(6)}{"Title".PadRight(30)}{"Times Borrowed"}");
        Console.WriteLine(new string('-', 60));

        var bookCounts = new List<KeyValuePair<Book, int>>();
        foreach (Book book in books)
        {
            int count = transactions.FindAll(t => t.ISBN == book.ISBN).Count;
            if (count > 0) bookCounts.Add(new KeyValuePair<Book, int>(book, count));
        }
        bookCounts.Sort((a, b) => b.Value.CompareTo(a.Value));

        int limit = Math.Min(bookCounts.Count, 10);
        for (int i = 0; i < limit; i++)
            Console.WriteLine($"  {(i + 1).ToString().PadRight(6)}{bookCounts[i].Key.Title.PadRight(30)}{bookCounts[i].Value}");
        Console.WriteLine(new string('-', 60));
    }

    public void LoadSampleData()
    {
        AddBook("978-0-06-112008-4", "To Kill a Mockingbird", "Harper Lee", Genre.Fiction, 5);
        AddBook("978-0-7432-7356-5", "1984", "George Orwell", Genre.Fiction, 3);
        AddBook("978-0-13-468599-1", "C# in Depth", "Jon Skeet", Genre.Technology, 4);
        AddBook("978-0-596-00712-6", "Head First Design", "Eric Freeman", Genre.Technology, 2);
        AddBook("978-0-06-093546-7", "Sapiens", "Yuval Noah Harari", Genre.History, 3);
        AddBook("978-0-06-024902-1", "Atomic Habits", "James Clear", Genre.SelfHelp, 6);

        RegisterMember("Nandhu Kumar", "9876543210");
        RegisterMember("Priya Sharma", "8765432109");
        RegisterMember("Rahul Verma", "7654321098");

        Console.WriteLine("  Sample data loaded: 6 books, 3 members.");
    }
}
