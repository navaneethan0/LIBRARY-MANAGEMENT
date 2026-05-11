
Library library = new Library();

Console.Clear();
Console.WriteLine("\n  🎉 Welcome to the Library Management System!");
Console.WriteLine("  ─────────────────────────────────────────────");

library.LoadSampleData();

bool running = true;

while (running)
{
    ShowMenu();

    Console.Write("  Enter your choice: ");
    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            HandleAddBook();
            break;
        case "2":
            library.ViewAllBooks();
            break;
        case "3":
            HandleSearchBook();
            break;
        case "4":
            HandleRegisterMember();
            break;
        case "5":
            library.ViewAllMembers();
            break;
        case "6":
            HandleSearchMember();
            break;
        case "7":
            HandleIssueBook();
            break;
        case "8":
            HandleReturnBook();
            break;
        case "9":
            library.ViewIssuedBooks();
            break;
        case "10":
            library.ViewOverdueBooks();
            break;
        case "11":
            HandleMemberHistory();
            break;
        case "12":
            HandleRemoveBook();
            break;
        case "13":
            HandleUpdateBook();
            break;
        case "14":
            library.ViewTopBorrowedBooks();
            break;
        case "0":
            running = false;
            Console.WriteLine("\n  👋 Thank you for using Library Management System!");
            Console.WriteLine("  Goodbye!\n");
            break;
        default:
            Console.WriteLine("\n  ⚠️  Invalid choice. Please enter 0-14.");
            break;
    }

    if (running)
    {
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey();
    }
}

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("  ------------------------------------------");
    Console.WriteLine("        📚 LIBRARY MANAGEMENT SYSTEM 📚");
    Console.WriteLine("  ------------------------------------------");
    Console.WriteLine();
    Console.WriteLine("    📖 BOOKS");
    Console.WriteLine("    1.  Add Book");
    Console.WriteLine("    2.  View All Books");
    Console.WriteLine("    3.  Search Book");
    Console.WriteLine();
    Console.WriteLine("    👤 MEMBERS");
    Console.WriteLine("    4.  Register Member");
    Console.WriteLine("    5.  View All Members");
    Console.WriteLine("    6.  Search Member");
    Console.WriteLine();
    Console.WriteLine("    🔄 TRANSACTIONS");
    Console.WriteLine("    7.  Issue Book");
    Console.WriteLine("    8.  Return Book");
    Console.WriteLine();
    Console.WriteLine("    📊 REPORTS");
    Console.WriteLine("    9.  View Issued Books");
    Console.WriteLine("    10. View Overdue Books");
    Console.WriteLine("    11. Member Borrowing History");
    Console.WriteLine();
    Console.WriteLine("    ⚙️  MANAGE");
    Console.WriteLine("    12. Remove Book");
    Console.WriteLine("    13. Update Book");
    Console.WriteLine("    14. Top Borrowed Books");
    Console.WriteLine();
    Console.WriteLine("    0.  Exit");
    Console.WriteLine();
    Console.WriteLine("  ------------------------------------------");
    Console.WriteLine();
}


void HandleAddBook()
{
    Console.WriteLine("\n  ── ADD NEW BOOK ──");

    Console.Write("  Enter ISBN: ");
    string isbn = Console.ReadLine() ?? "";

    Console.Write("  Enter Title: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("  Enter Author: ");
    string author = Console.ReadLine() ?? "";

    Console.WriteLine("  Available Genres:");
    Genre[] genres = (Genre[])Enum.GetValues(typeof(Genre));
    for (int i = 0; i < genres.Length; i++)
    {
        Console.WriteLine($"    {i}. {genres[i]}");
    }
    Console.Write("  Enter Genre number: ");
    string genreInput = Console.ReadLine() ?? "0";

    Genre selectedGenre = Genre.Other;
    if (int.TryParse(genreInput, out int genreIndex) && genreIndex >= 0 && genreIndex < genres.Length)
    {
        selectedGenre = genres[genreIndex];
    }
    else
    {
        Console.WriteLine("  ⚠️  Invalid genre. Defaulting to 'Other'.");
    }

    Console.Write("  Enter Total Copies: ");
    string copiesInput = Console.ReadLine() ?? "1";
    int totalCopies = 1;
    if (int.TryParse(copiesInput, out int parsed) && parsed > 0)
    {
        totalCopies = parsed;
    }
    else
    {
        Console.WriteLine("  ⚠️  Invalid number. Defaulting to 1 copy.");
    }

    if (string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
    {
        Console.WriteLine("\n  ISBN, Title, and Author cannot be empty.");
        return;
    }

    bool success = library.AddBook(isbn, title, author, selectedGenre, totalCopies);

    if (success)
        Console.WriteLine($"\n  Book '{title}' added successfully!");
    else
        Console.WriteLine($"\n  A book with ISBN '{isbn}' already exists.");
}

void HandleSearchBook()
{
    Console.Write("\n  Enter search term (title/author/ISBN): ");
    string searchTerm = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        Console.WriteLine("  ⚠️  Please enter a search term.");
        return;
    }

    library.SearchBook(searchTerm);
}

void HandleRegisterMember()
{
    Console.WriteLine("\n  ── REGISTER NEW MEMBER ──");

    Console.Write("  Enter Name: ");
    string name = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("  Name cannot be empty.");
        return;
    }

    Console.Write("  Enter Phone (10 digits): ");
    string phone = Console.ReadLine() ?? "";

    if (!Member.IsValidPhone(phone))
    {
        Console.WriteLine("  Phone must be exactly 10 digits.");
        return;
    }

    Member newMember = library.RegisterMember(name, phone);
    Console.WriteLine($"\n  Member registered successfully!");
    Console.WriteLine($"  🆔 Member ID: {newMember.MemberId}");
    Console.WriteLine($"  📝 Name: {newMember.Name}");
    Console.WriteLine($"  📅 Registered: {newMember.RegistrationDate:dd-MM-yyyy}");
}

void HandleSearchMember()
{
    Console.Write("\n  Enter search term (name/member ID): ");
    string searchTerm = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        Console.WriteLine("  ⚠️  Please enter a search term.");
        return;
    }

    library.SearchMember(searchTerm);
}

void HandleIssueBook()
{
    Console.WriteLine("\n  ── ISSUE BOOK ──");

    Console.Write("  Enter Member ID (e.g., M001): ");
    string memberId = Console.ReadLine() ?? "";

    Console.Write("  Enter Book ISBN: ");
    string isbn = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(memberId) || string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("  Member ID and ISBN cannot be empty.");
        return;
    }

    string result = library.IssueBook(memberId.ToUpper(), isbn);
    Console.WriteLine($"\n  {result}");
}

void HandleReturnBook()
{
    Console.WriteLine("\n  ── RETURN BOOK ──");

    Console.Write("  Enter Member ID (e.g., M001): ");
    string memberId = Console.ReadLine() ?? "";

    Console.Write("  Enter Book ISBN: ");
    string isbn = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(memberId) || string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("  Member ID and ISBN cannot be empty.");
        return;
    }

    string result = library.ReturnBook(memberId.ToUpper(), isbn);
    Console.WriteLine($"\n  {result}");
}

void HandleMemberHistory()
{
    Console.Write("\n  Enter Member ID (e.g., M001): ");
    string memberId = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(memberId))
    {
        Console.WriteLine("  ⚠️  Please enter a Member ID.");
        return;
    }

    library.ViewMemberHistory(memberId.ToUpper());
}

void HandleRemoveBook()
{
    Console.Write("\n  Enter ISBN of book to remove: ");
    string isbn = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("  ⚠️  Please enter an ISBN.");
        return;
    }

    string result = library.RemoveBook(isbn);
    Console.WriteLine($"\n  {result}");
}

void HandleUpdateBook()
{
    Console.WriteLine("\n  ── UPDATE BOOK ──");

    Console.Write("  Enter ISBN of book to update: ");
    string isbn = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(isbn))
    {
        Console.WriteLine("  ⚠️  Please enter an ISBN.");
        return;
    }

    Console.Write("  Enter new Title: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("  Enter new Author: ");
    string author = Console.ReadLine() ?? "";

    Console.WriteLine("  Available Genres:");
    Genre[] genres = (Genre[])Enum.GetValues(typeof(Genre));
    for (int i = 0; i < genres.Length; i++)
        Console.WriteLine($"    {i}. {genres[i]}");
    Console.Write("  Enter Genre number: ");
    string genreInput = Console.ReadLine() ?? "0";

    Genre selectedGenre = Genre.Other;
    if (int.TryParse(genreInput, out int genreIndex) && genreIndex >= 0 && genreIndex < genres.Length)
        selectedGenre = genres[genreIndex];

    Console.Write("  Enter new Total Copies: ");
    string copiesInput = Console.ReadLine() ?? "1";
    int totalCopies = 1;
    if (int.TryParse(copiesInput, out int parsed) && parsed > 0)
        totalCopies = parsed;

    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
    {
        Console.WriteLine("\n  Title and Author cannot be empty.");
        return;
    }

    string result = library.UpdateBook(isbn, title, author, selectedGenre, totalCopies);
    Console.WriteLine($"\n  {result}");
}
