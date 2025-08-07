using library_management_system.Models.Books;
using library_management_system.Models.Members;
using Microsoft.EntityFrameworkCore;

namespace library_management_system.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly DbContextOptions options;

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            this.options = options;
        }

        public DbSet<Book> books { get; set; }
        public DbSet<Member> members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn(); // Configure as identity column
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Genre).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Pages).IsRequired();
                
                // Configure relationship with Member
                entity.HasOne(e => e.Member)
                      .WithMany(m => m.RentedBooks)
                      .HasForeignKey(e => e.rentedby)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Member entity
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn(); // Configure as identity column
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                
                // Configure unique email constraint
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Members
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    Id = 1,
                    Name = "Yishak Hailu",
                    Email = "yishak.110402@gmail.com",
                    PhoneNumber = "0956023021",
                    PasswordHash = "admin123", // Plain text for testing
                    Role = "Admin"
                },
                new Member
                {
                    Id = 2,
                    Name = "Yohannes Hailu",
                    Email = "johnny@gmail.com",
                    PhoneNumber = "0906744603",
                    PasswordHash = "member123", // Plain text for testing
                    Role = "Member"
                },
                new Member
                {
                    Id = 3,
                    Name = "Tsinat Getahun",
                    Email = "tsinat@gmail.com",
                    PhoneNumber = "0977452590",
                    PasswordHash = "member123", // Plain text for testing
                    Role = "Member"
                }
            );

            // Seed Books
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Name = "Sherlock Holmes",
                    Author = "Johnny",
                    Genre = "Action",
                    Pages = 1000,
                    Description = "A thrilling detective story featuring the famous Sherlock Holmes."
                },
                new Book
                {
                    Id = 2,
                    Name = "Sherlock Holmes",
                    Author = "Johnny",
                    Genre = "Action",
                    Pages = 1000,
                    Description = "A thrilling detective story featuring the famous Sherlock Holmes."
                },
                new Book
                {
                    Id = 3,
                    Name = "Sherlock Holmes",
                    Author = "Johnny",
                    Genre = "Action",
                    Pages = 1000,
                    Description = "A thrilling detective story featuring the famous Sherlock Holmes."
                },
                new Book
                {
                    Id = 4,
                    Name = "Sherlock Holmes",
                    Author = "Johnny",
                    Genre = "Action",
                    Pages = 1000,
                    Description = "A thrilling detective story featuring the famous Sherlock Holmes."
                }
            );
        }



    }
}
