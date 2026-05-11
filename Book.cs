

public enum Genre
{
    Fiction,
    NonFiction,
    Science,
    Technology,
    History,
    Biography,
    SelfHelp,
    Mystery,
    Romance,
    Other
}


public class Book
{

    public string ISBN { get; set; }

    public string Title { get; set; }

    public string Author { get; set; }

    public Genre Genre { get; set; }

    public int TotalCopies { get; set; }

    public int AvailableCopies { get; set; }


    public Book(string isbn, string title, string author, Genre genre, int totalCopies)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
        Genre = genre;
        TotalCopies = totalCopies;

        AvailableCopies = totalCopies;
    }


    public override string ToString()
    {
        return $"| {ISBN.PadRight(16)} " +
               $"| {Title.PadRight(25)} " +
               $"| {Author.PadRight(20)} " +
               $"| {Genre.ToString().PadRight(12)} " +
               $"| {TotalCopies.ToString().PadRight(6)} " +
               $"| {AvailableCopies.ToString().PadRight(6)} |";
    }


    public static string GetTableHeader()
    {
        string separator = new string('-', 107);
        string header = $"| {"ISBN".PadRight(16)} " +
                        $"| {"Title".PadRight(25)} " +
                        $"| {"Author".PadRight(20)} " +
                        $"| {"Genre".PadRight(12)} " +
                        $"| {"Total".PadRight(6)} " +
                        $"| {"Avail".PadRight(6)} |";

        return $"{separator}\n{header}\n{separator}";
    }

    public static string GetTableFooter()
    {
        return new string('-', 107);
    }
}
