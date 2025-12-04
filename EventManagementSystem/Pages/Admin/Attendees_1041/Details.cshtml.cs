using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Data;
using EventManagementSystem.Entity;

namespace EventManagementSystem.Pages.Admin.Attendees_1041
{
    public class DetailsModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public DetailsModel(EventManagementSystem.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public _1041_Attendee _1041_Attendee { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1041_attendee = await _context._1041_Attendees.FirstOrDefaultAsync(m => m.Id == id);

            if (_1041_attendee is not null)
            {
                _1041_Attendee = _1041_attendee;

                return Page();
            }

            return NotFound();
        }
    }
}
