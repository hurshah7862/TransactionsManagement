using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TransactionsManagement.Models;

namespace TransactionsManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
