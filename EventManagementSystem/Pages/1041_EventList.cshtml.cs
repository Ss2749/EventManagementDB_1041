using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagementSystem.Pages
{
    public class _1041_EventListModel : PageModel
    {
        public List<string> EventTitles { get; set; } = new List<string>();
        public void OnGet()
        {
            EventTitles.Add("Annual Developer Conference");
            EventTitles.Add("Client Workshop on New Features");
            EventTitles.Add("Team Building Luncheon");
            EventTitles.Add("Q3 Project Review");
        }
    }
}
