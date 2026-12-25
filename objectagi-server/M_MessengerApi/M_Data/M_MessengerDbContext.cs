using M_Models;
using Microsoft.EntityFrameworkCore;

namespace M_Data
{
    public class M_MessengerDbContext : DbContext
    {
        public M_MessengerDbContext(DbContextOptions<M_MessengerDbContext> M_options)
            : base(M_options)
        {
        }

        public DbSet<M_Contact> M_Contacts { get; set; }
        public DbSet<M_ContactEmail> M_ContactEmails { get; set; }
        public DbSet<M_ContactPhoneNumber> M_ContactPhoneNumbers { get; set; }
        public DbSet<M_ContactAttachment> M_ContactAttachments { get; set; }
        public DbSet<M_Chat> M_Chats { get; set; }
        public DbSet<M_ChatContact> M_ChatContacts { get; set; }
        public DbSet<M_Message> M_Messages { get; set; }
        public DbSet<M_Profile> M_Profiles { get; set; }

        protected override void OnModelCreating(ModelBuilder M_modelBuilder)
        {
            base.OnModelCreating(M_modelBuilder);

            // Configure M_Contact
            M_modelBuilder.Entity<M_Contact>(entity =>
            {
                entity.ToTable("Contacts", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_Avatar).HasColumnName("avatar");
                entity.Property(e => e.M_Name).HasColumnName("name");
                entity.Property(e => e.M_About).HasColumnName("about");
                entity.Property(e => e.M_Status).HasColumnName("status");
                entity.Property(e => e.M_Title).HasColumnName("title");
                entity.Property(e => e.M_Company).HasColumnName("company");
                entity.Property(e => e.M_Birthday).HasColumnName("birthday");
                entity.Property(e => e.M_Address).HasColumnName("address");
                entity.Property(e => e.M_IsSystem).HasColumnName("isSystem");

                // --- NEW PRIVACY & OWNERSHIP MAPPINGS ---
                entity.Property(e => e.M_IsPublic).HasColumnName("isPublic");
                entity.Property(e => e.M_UserId).HasColumnName("userId");
            });

            // Configure M_ContactEmail
            M_modelBuilder.Entity<M_ContactEmail>(entity =>
            {
                entity.ToTable("ContactEmails", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_ContactId).HasColumnName("contactId");
                entity.Property(e => e.M_Email).HasColumnName("email");
                entity.Property(e => e.M_Label).HasColumnName("label");
            });

            // Configure M_ContactPhoneNumber
            M_modelBuilder.Entity<M_ContactPhoneNumber>(entity =>
            {
                entity.ToTable("ContactPhoneNumbers", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_ContactId).HasColumnName("contactId");
                entity.Property(e => e.M_Country).HasColumnName("country");
                entity.Property(e => e.M_PhoneNumber).HasColumnName("phoneNumber");
                entity.Property(e => e.M_Label).HasColumnName("label");
            });

            // Configure M_ContactAttachment
            M_modelBuilder.Entity<M_ContactAttachment>(entity =>
            {
                entity.ToTable("ContactAttachments", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_ContactId).HasColumnName("contactId");
                entity.Property(e => e.M_Type).HasColumnName("type");
                entity.Property(e => e.M_Value).HasColumnName("value");
            });

            // Configure M_Chat
            M_modelBuilder.Entity<M_Chat>(entity =>
            {
                entity.ToTable("Chats", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_UnreadCount).HasColumnName("unreadCount");
                entity.Property(e => e.M_Muted).HasColumnName("muted");
                entity.Property(e => e.M_LastMessage).HasColumnName("lastMessage");
                entity.Property(e => e.M_LastMessageAt).HasColumnName("lastMessageAt");
            });

            // Configure M_ChatContact
            M_modelBuilder.Entity<M_ChatContact>(entity =>
            {
                entity.ToTable("ChatContacts", schema: "messenger");
                entity.HasKey(e => new { e.M_ChatId, e.M_ContactId });
                entity.Property(e => e.M_ChatId).HasColumnName("chatId");
                entity.Property(e => e.M_ContactId).HasColumnName("contactId");
            });

            // Configure M_Message
            M_modelBuilder.Entity<M_Message>(entity =>
            {
                entity.ToTable("Messages", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_ChatId).HasColumnName("chatId");
                entity.Property(e => e.M_ContactId).HasColumnName("contactId");
                entity.Property(e => e.M_Value).HasColumnName("value");
                entity.Property(e => e.M_CreatedAt).HasColumnName("createdAt");
            });

            // Configure M_Profile
            M_modelBuilder.Entity<M_Profile>(entity =>
            {
                entity.ToTable("Profiles", schema: "messenger");
                entity.HasKey(e => e.M_Id);
                entity.Property(e => e.M_Id).HasColumnName("id");
                entity.Property(e => e.M_Name).HasColumnName("name");
                entity.Property(e => e.M_Email).HasColumnName("email");
                entity.Property(e => e.M_Status).HasColumnName("status");
                entity.Property(e => e.M_Avatar).HasColumnName("avatar");
                entity.Property(e => e.M_About).HasColumnName("about");
            });

            // Configure relationships
            M_modelBuilder.Entity<M_Contact>()
                .HasMany(M_c => M_c.M_Emails)
                .WithOne(M_e => M_e.M_Contact)
                .HasForeignKey(M_e => M_e.M_ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Contact>()
                .HasMany(M_c => M_c.M_PhoneNumbers)
                .WithOne(M_p => M_p.M_Contact)
                .HasForeignKey(M_p => M_p.M_ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Contact>()
                .HasMany(M_c => M_c.M_Attachments)
                .WithOne(M_a => M_a.M_Contact)
                .HasForeignKey(M_a => M_a.M_ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Chat>()
                .HasMany(M_c => M_c.M_ChatContacts)
                .WithOne(M_cc => M_cc.M_Chat)
                .HasForeignKey(M_cc => M_cc.M_ChatId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Contact>()
                .HasMany(M_c => M_c.M_ChatContacts)
                .WithOne(M_cc => M_cc.M_Contact)
                .HasForeignKey(M_cc => M_cc.M_ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Chat>()
                .HasMany(M_c => M_c.M_Messages)
                .WithOne(M_m => M_m.M_Chat)
                .HasForeignKey(M_m => M_m.M_ChatId)
                .OnDelete(DeleteBehavior.Cascade);

            M_modelBuilder.Entity<M_Contact>()
                .HasMany(M_c => M_c.M_Messages)
                .WithOne(M_m => M_m.M_Contact)
                .HasForeignKey(M_m => M_m.M_ContactId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}