namespace ButtaLoveMVC.Data.Contacts
{
    public class Client
    {
        public string? Name { get; set; }
        public string? Business { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        // Helper property to return the formatted number
        public string FormattedPhone
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Phone)) return string.Empty;

                // Remove any existing formatting just in case
                var digits = new string(Phone.Where(char.IsDigit).ToArray());

                if (digits.Length == 11)
                {
                    return $"{digits[0]}({digits.Substring(1, 3)}){digits.Substring(4, 3)}-{digits.Substring(7)}";
                }

                return Phone; // Return raw if it doesn't match 11 digits
            }
        }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Zip { get; set; }
    }
}
