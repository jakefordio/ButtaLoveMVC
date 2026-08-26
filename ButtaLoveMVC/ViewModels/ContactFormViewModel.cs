using System.ComponentModel;

namespace ButtaLoveMVC.ViewModels
{
    public class ContactFormViewModel
    {
        [DisplayName("Your Name")]
        public required string Name { get; set; }
        public string Subject
        {
            get { return $"Contact form submission from {Name}"; }
        }
        public required string Email { get; set; }
        public required string Message { get; set; }
    }
}
