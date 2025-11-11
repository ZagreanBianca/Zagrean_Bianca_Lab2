using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Zagrean_Bianca_Lab2.Models;

namespace Zagrean_Bianca_Lab2.Data
{
    public class Zagrean_Bianca_Lab2Context : DbContext
    {
        public Zagrean_Bianca_Lab2Context (DbContextOptions<Zagrean_Bianca_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Zagrean_Bianca_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Zagrean_Bianca_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Zagrean_Bianca_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Zagrean_Bianca_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Zagrean_Bianca_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Zagrean_Bianca_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
