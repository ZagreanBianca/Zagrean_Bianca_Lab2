using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Zagrean_Bianca_Lab2.Data;
using Zagrean_Bianca_Lab2.Models;

namespace Zagrean_Bianca_Lab2.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context _context;

        public DetailsModel(Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }
            return Page();
        }
    }
}
