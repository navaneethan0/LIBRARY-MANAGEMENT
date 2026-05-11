
public class Transaction
{

    public string MemberId { get; set; }

    public string ISBN { get; set; }

    public DateTime IssueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public decimal Fine { get; set; }

    public bool IsActive { get; set; }


    public const int ALLOWED_DAYS = 14;

    public const decimal FINE_PER_DAY = 10;


    public Transaction(string memberId, string isbn)
    {
        MemberId = memberId;
        ISBN = isbn;

        IssueDate = DateTime.Now;

        ReturnDate = null;

        Fine = 0;

        IsActive = true;
    }


    public decimal ReturnBook()
    {
        ReturnDate = DateTime.Now;

        TimeSpan duration = ReturnDate.Value - IssueDate;
        int totalDays = duration.Days;

        if (totalDays > ALLOWED_DAYS)
        {
            int overdueDays = totalDays - ALLOWED_DAYS;

            Fine = overdueDays * FINE_PER_DAY;
        }
        else
        {
            Fine = 0;
        }

        IsActive = false;

        return Fine;
    }


    public DateTime GetDueDate()
    {
        return IssueDate.AddDays(ALLOWED_DAYS);
    }


    public bool IsOverdue()
    {
        if (!IsActive)
        {
            return false;
        }

        return DateTime.Now > GetDueDate();
    }


    public override string ToString()
    {
        string returnDateStr = ReturnDate.HasValue
            ? ReturnDate.Value.ToString("dd-MM-yyyy")
            : "Not Returned";

        string status = IsActive ? "Issued" : "Returned";

        return $"| {MemberId.PadRight(10)} " +
               $"| {ISBN.PadRight(16)} " +
               $"| {IssueDate.ToString("dd-MM-yyyy").PadRight(12)} " +
               $"| {GetDueDate().ToString("dd-MM-yyyy").PadRight(12)} " +
               $"| {returnDateStr.PadRight(14)} " +
               $"| {"₹" + Fine.ToString("F0").PadRight(8)} " +
               $"| {status.PadRight(10)} |";
    }

    public static string GetTableHeader()
    {
        string separator = new string('-', 107);
        string header = $"| {"Member ID".PadRight(10)} " +
                        $"| {"ISBN".PadRight(16)} " +
                        $"| {"Issue Date".PadRight(12)} " +
                        $"| {"Due Date".PadRight(12)} " +
                        $"| {"Return Date".PadRight(14)} " +
                        $"| {"Fine".PadRight(9)} " +
                        $"| {"Status".PadRight(10)} |";

        return $"{separator}\n{header}\n{separator}";
    }

    public static string GetTableFooter()
    {
        return new string('-', 107);
    }
}
