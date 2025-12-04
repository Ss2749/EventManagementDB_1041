using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Data;
using EventManagementSystem.Entity;

namespace EventManagementSystem.Pages.Admin.Venues_1041
{
    public class EditModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public EditModel(EventManagementSystem.Data.ApplicationDbContext context)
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

            var _1041_venue =  await _context._1041_Venue.FirstOrDefaultAsync(m => m.Id == id);
            if (_1041_venue == null)
            {
                return NotFound();
            }
            _1041_Venue = _1041_venue;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(_1041_Venue).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_1041_VenueExists(_1041_Venue.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool _1041_VenueExists(int id)
        {
            return _context._1041_Venue.Any(e => e.Id == id);
        }
    }
}
