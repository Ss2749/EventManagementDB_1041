using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EventManagementSystem.Data;
using EventManagementSystem.Entity;

namespace EventManagementSystem.Pages.Admin.Attendees_1041
{
    public class CreateModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public CreateModel(EventManagementSystem.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public _1041_Attendee _1041_Attendee { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context._1041_Attendees.Add(_1041_Attendee);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
