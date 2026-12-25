// M_Data/ContactManagementDbContext.cs
using Microsoft.EntityFrameworkCore;
using M_Models;

namespace M_Data
{
    public class ContactManagementDbContext : DbContext
    {
        public ContactManagementDbContext(DbContextOptions<ContactManagementDbContext> options)
            : base(options)
        {
        }

        public DbSet<MessengerContact> MessengerContacts { get; set; }
        public DbSet<ContactEmail> ContactEmails { get; set; }
        public DbSet<ContactPhoneNumber> ContactPhoneNumbers { get; set; }
        public DbSet<Country> Countries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MessengerContact>(entity =>
            {
                entity.ToTable("messenger_contacts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.Avatar).HasColumnName("avatar").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.Background).HasColumnName("background").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.Name).HasColumnName("name").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.Email).HasColumnName("email").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.About).HasColumnName("about").HasColumnType("NVARCHAR(MAX)");
                entity.Property(e => e.Status).HasColumnName("status").HasColumnType("NVARCHAR(50)");
                entity.Property(e => e.CountryId).HasColumnName("countryId").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.Title).HasColumnName("title").HasColumnType("NVARCHAR(100)");
                entity.Property(e => e.Company).HasColumnName("company").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.Birthday).HasColumnName("birthday").HasColumnType("DATE");
                entity.Property(e => e.Address).HasColumnName("address").HasColumnType("NVARCHAR(500)");
                entity.Property(e => e.Notes).HasColumnName("notes").HasColumnType("NVARCHAR(MAX)");
                entity.HasOne(e => e.Country)
                      .WithMany()
                      .HasForeignKey(e => e.CountryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ContactEmail>(entity =>
            {
                entity.ToTable("contact_emails");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.ContactId).HasColumnName("contactId").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.Email).HasColumnName("email").HasColumnType("NVARCHAR(255)");
                entity.Property(e => e.Label).HasColumnName("label").HasColumnType("NVARCHAR(50)");
                entity.HasOne(e => e.Contact)
                      .WithMany(c => c.Emails)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ContactPhoneNumber>(entity =>
            {
                entity.ToTable("contact_phone_numbers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.ContactId).HasColumnName("contactId").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.Country).HasColumnName("country").HasColumnType("NVARCHAR(2)");
                entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber").HasColumnType("NVARCHAR(20)");
                entity.Property(e => e.Label).HasColumnName("label").HasColumnType("NVARCHAR(50)");
                entity.HasOne(e => e.Contact)
                      .WithMany(c => c.PhoneNumbers)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("Countries");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasColumnType("NVARCHAR(36)");
                entity.Property(e => e.Title).HasColumnName("title").HasColumnType("NVARCHAR(100)");
                entity.Property(e => e.Iso).HasColumnName("iso").HasColumnType("NVARCHAR(2)");
                entity.Property(e => e.Code).HasColumnName("code").HasColumnType("NVARCHAR(10)");
                entity.Property(e => e.FlagImagePos).HasColumnName("flagImagePos").HasColumnType("NVARCHAR(100)");
            });
        }
    }

    // Models (place these in M_Models, or move to a separate file if preferred)
    public class MessengerContact
    {
        public string Id { get; set; }
        public string? Avatar { get; set; }
        public string? Background { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string? About { get; set; }
        public string? Status { get; set; }
        public string? CountryId { get; set; }
        public Country? Country { get; set; }
        public List<ContactEmail> Emails { get; set; } = new List<ContactEmail>();
        public List<ContactPhoneNumber> PhoneNumbers { get; set; } = new List<ContactPhoneNumber>();
        public string? Title { get; set; }
        public string? Company { get; set; }
        public DateTime? Birthday { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
    }

    public class ContactEmail
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string Email { get; set; }
        public string? Label { get; set; }
        public MessengerContact Contact { get; set; }
    }

    public class ContactPhoneNumber
    {
        public string Id { get; set; }
        public string ContactId { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string? Label { get; set; }
        public MessengerContact Contact { get; set; }
    }

    public class Country
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Iso { get; set; }
        public string? Code { get; set; }
        public string? FlagImagePos { get; set; }
    }
}