
public class Member
{

    private static int _memberCounter = 0;


    public string MemberId { get; private set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public DateTime RegistrationDate { get; set; }


    public Member(string name, string phone)
    {
        _memberCounter++;

        MemberId = "M" + _memberCounter.ToString("D3");

        Name = name;
        Phone = phone;

        RegistrationDate = DateTime.Now;
    }


    public static bool IsValidPhone(string phone)
    {
        if (phone.Length != 10)
        {
            return false;
        }

        foreach (char character in phone)
        {
            if (!char.IsDigit(character))
            {
                return false;
            }
        }

        return true;
    }


    public override string ToString()
    {
        return $"| {MemberId.PadRight(10)} " +
               $"| {Name.PadRight(25)} " +
               $"| {Phone.PadRight(12)} " +
               $"| {RegistrationDate.ToString("dd-MM-yyyy").PadRight(14)} |";
    }

    public static string GetTableHeader()
    {
        string separator = new string('-', 76);
        string header = $"| {"Member ID".PadRight(10)} " +
                        $"| {"Name".PadRight(25)} " +
                        $"| {"Phone".PadRight(12)} " +
                        $"| {"Registered".PadRight(14)} |";

        return $"{separator}\n{header}\n{separator}";
    }

    public static string GetTableFooter()
    {
        return new string('-', 76);
    }
}
