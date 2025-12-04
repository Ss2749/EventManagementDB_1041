using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Data;
using EventManagementSystem.Entity;

namespace EventManagementSystem.Pages.Admin.Venues_1041
{
    public class DeleteModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public DeleteModel(EventManagementSystem.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public _1041_Venue _1041_Venue { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1041_venue = await _context._1041_Venue.FirstOrDefaultAsync(m => m.Id == id);

            if (_1041_venue is not null)
            {
                _1041_Venue = _1041_venue;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1041_venue = await _context._1041_Venue.FindAsync(id);
            if (_1041_venue != null)
            {
                _1041_Venue = _1041_venue;
                _context._1041_Venue.Remove(_1041_Venue);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
