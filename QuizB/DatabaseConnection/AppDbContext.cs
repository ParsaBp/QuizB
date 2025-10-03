using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuizB.NewFolder;

namespace QuizB.DatabaseConnection
{
   public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server = LAPTOP-H4J70AS8\SQLEXPRESS;Integrated Security=true; DataBase=AppBank;TrustServerCertificate=True;");
        }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Card>()
                .HasKey(p => p.CardNumber);


            modelBuilder.Entity<Transaction>()
                .HasOne(p => p.SourcCard)
                .WithMany(p => p.SourceTransactions)
                .HasForeignKey(p => p.SourceCardNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(p => p.DestinationCard)
                .WithMany(p => p.DestinationTransactions)
                .HasForeignKey(p => p.DestinationCardNumber)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
