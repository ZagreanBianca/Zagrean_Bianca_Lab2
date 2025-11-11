using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Zagrean_Bianca_Lab2.Data;
using Zagrean_Bianca_Lab2.Models;

namespace Zagrean_Bianca_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context _context;

        public IndexModel(Zagrean_Bianca_Lab2.Data.Zagrean_Bianca_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; }
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string CurrentFilter { get; set; }


        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string
searchString)
        {
            BookD = new BookData();
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString;

            // Reîncarcă mereu datele din baza de date (fără cache)
            BookD.Books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking() // <— păstrăm, dar forțăm recitirea completă
                .OrderBy(b => b.Title)
                .ToListAsync();
            if (!String.IsNullOrEmpty(searchString))
            {
                BookD.Books = BookD.Books.Where(s => s.Author.FirstName.Contains(searchString)

               || s.Author.LastName.Contains(searchString)
               || s.Title.Contains(searchString));

                if (id != null)
                {
                    BookID = id.Value;
                    Book book = BookD.Books.Single(i => i.ID == id.Value);
                    BookD.Categories = book.BookCategories.Select(s => s.Category);
                }
                switch (sortOrder)
                {
                    case "title_desc":
                        BookD.Books = BookD.Books.OrderByDescending(s =>
                       s.Title);
                        break;
                    case "author_desc":
                        BookD.Books = BookD.Books.OrderByDescending(s =>
                       s.Author.FullName);
                        break;
                    case "author":
                        BookD.Books = BookD.Books.OrderBy(s =>
                       s.Author.FullName);
                        break;
                    default:
                        BookD.Books = BookD.Books.OrderBy(s => s.Title);
                        break;

                }

            }

        }
    }
}
