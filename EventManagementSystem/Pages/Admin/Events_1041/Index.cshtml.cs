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
    public class IndexModel : PageModel
    {
        private readonly EventManagementSystem.Data.ApplicationDbContext _context;

        public IndexModel(EventManagementSystem.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<_1041_Event> _1041_Event { get;set; } = default!;

        public async Task OnGetAsync()
        {
            _1041_Event = await _context._1041_Events.ToListAsync();
        }
    }
}
