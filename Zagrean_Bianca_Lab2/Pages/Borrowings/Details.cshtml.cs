using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Zagrean_Bianca_Lab2.Data;
using Zagrean_Bianca_Lab2.Models;

namespace Zagrean_Bianca_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context _context;

        public DetailsModel(Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Borrowing == null)
                return NotFound();

            Borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book).ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
                return NotFound();

            return Page();
        }
    }
}
