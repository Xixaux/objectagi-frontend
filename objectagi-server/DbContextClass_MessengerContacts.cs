using Microsoft.EntityFrameworkCore;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_Contacts : DbContext
    {
        public ApplicationDbContext_Contacts(DbContextOptions<ApplicationDbContext_Contacts> options)
            : base(options)
        {
        }

        public DbSet<MessengerContact> MessengerContacts { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<ContactEmail> ContactEmails { get; set; }
        public DbSet<ContactPhoneNumber> ContactPhoneNumbers { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContactTag> ContactTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MessengerContact>(entity =>
            {
                entity.ToTable("messenger_contacts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36);
                entity.Property(e => e.Avatar).HasMaxLength(100);
                entity.Property(e => e.Background).HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.About).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(20);
                entity.Property(e => e.CountryId).HasMaxLength(36);
                entity.HasOne(e => e.Country)
                      .WithMany()
                      .HasForeignKey(e => e.CountryId)
                      .HasConstraintName("FK_messenger_contacts_countries");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("countries");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Iso).IsRequired().HasMaxLength(2);
                entity.Property(e => e.Code).HasMaxLength(10);
                entity.Property(e => e.FlagImagePos).HasMaxLength(100);
            });

            modelBuilder.Entity<ContactEmail>(entity =>
            {
                entity.ToTable("contact_emails");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36);
                entity.Property(e => e.ContactId).IsRequired().HasMaxLength(36);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Label).HasMaxLength(50);
                entity.HasOne<MessengerContact>()
                      .WithMany(c => c.Emails)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_contact_emails_messenger_contacts");
            });

            modelBuilder.Entity<ContactPhoneNumber>(entity =>
            {
                entity.ToTable("contact_phone_numbers");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36);
                entity.Property(e => e.ContactId).IsRequired().HasMaxLength(36);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(2);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Label).HasMaxLength(50);
                entity.HasOne<MessengerContact>()
                      .WithMany(c => c.PhoneNumbers)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_contact_phone_numbers_messenger_contacts");
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("tags"); // Changed from "contact_tags"
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(36);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<ContactTag>(entity =>
            {
                entity.ToTable("contact_tags");
                entity.HasKey(e => new { e.ContactId, e.TagId });
                entity.Property(e => e.ContactId).HasMaxLength(36);
                entity.Property(e => e.TagId).HasMaxLength(36);
                entity.HasOne(e => e.Contact)
                      .WithMany(c => c.ContactTags)
                      .HasForeignKey(e => e.ContactId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_contact_tags_messenger_contacts");
                entity.HasOne(e => e.Tag)
                      .WithMany()
                      .HasForeignKey(e => e.TagId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_contact_tags_tags"); // References "tags"
            });
        }
    }
}