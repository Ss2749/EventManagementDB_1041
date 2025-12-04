using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Data;
using EventManagementSystem.Entity;

namespace EventManagementSystem.Pages.Admin.Events_1041
{
    public class DeleteModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public DeleteModel(EventManagementSystem.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public _1041_Event _1041_Event { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var _1041_event = await _context._1041_Events.FirstOrDefaultAsync(m => m.Id == id);

            if (_1041_event is not null)
            {
                _1041_Event = _1041_event;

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

            var _1041_event = await _context._1041_Events.FindAsync(id);
            if (_1041_event != null)
            {
                _1041_Event = _1041_event;
                _context._1041_Events.Remove(_1041_Event);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
