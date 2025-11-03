using System;
using System.Text.Json;
using TransactionsManagement.Data;
using TransactionsManagement.Models;

namespace TransactionsManagement.Services
{
    public static class SeedService
    {
        public static void SeedTransactions(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!context.Transactions.Any())
            {
                var json = File.ReadAllText("transactions.json");
                var transactions = JsonSerializer.Deserialize<List<Transaction>>(json);
                if (transactions != null && transactions.Any())
                {
                    context.Transactions.AddRange(transactions);
                    context.SaveChanges();
                }
            }
        }
    }
}
