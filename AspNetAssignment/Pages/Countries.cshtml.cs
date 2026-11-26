using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetAssignment.Pages
{
    public class CountriesModel : PageModel
    {
        public List<string> Countries { get; set; } = new List<string>
        {
            "Georgia - Tbilisi",
            "France - Paris",
            "Italy - Rome",
            "Germany - Berlin",
            "Spain - Madrid"
        };

        public void OnGet()
        {
        }
    }
}