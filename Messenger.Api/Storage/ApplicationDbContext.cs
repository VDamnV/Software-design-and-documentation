using Microsoft.EntityFrameworkCore;
using Messenger.Api.Models;

namespace Messenger.Api.Storage
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
            // Створюємо базу даних (messenger.db), якщо вона ще не існує
            Database.EnsureCreated();
        }

        // Визначаємо таблицю для повідомлень
        public DbSet<Message> Messages { get; set; }
        
        // Визначаємо таблицю для користувачів
        public DbSet<User> Users { get; set; }
        
        // Визначаємо таблицю для діалогів
        public DbSet<Conversation> Conversations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>()
                .Property(m => m.Status)
                .HasConversion<string>();
                
            base.OnModelCreating(modelBuilder);
        }
    }
}