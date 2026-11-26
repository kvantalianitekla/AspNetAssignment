using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetAssignment.Pages
{
    public class IndexModel : PageModel
    {
        public int DayOfYear { get; set; }
        public char RandomLetter { get; set; }

        public List<string> Restaurants { get; set; } = new List<string>
        {
            "Italian Garden",
            "Cafe Palermo",
            "Old Town Restaurant",
            "Green House"
        };

        public void OnGet()
        {
            DayOfYear = DateTime.Now.DayOfYear;

            Random random = new Random();
            RandomLetter = (char)random.Next('A', 'Z' + 1);
        }
    }
}