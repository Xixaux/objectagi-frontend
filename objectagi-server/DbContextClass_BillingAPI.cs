using Microsoft.EntityFrameworkCore;

namespace FrontEndObjectAGI.Server.Models
{
    public class ApplicationDbContext_BillingAPI : DbContext
    {
        public ApplicationDbContext_BillingAPI(DbContextOptions<ApplicationDbContext_BillingAPI> options)
            : base(options)
        {
        }

        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserSubscription>(entity =>
            {
                entity.ToTable("user_subscriptions", "billing");
                entity.HasKey(e => e.SubscriptionId);

                entity.Property(e => e.SubscriptionId)
                    .HasColumnName("subscription_id");

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id");

                entity.Property(e => e.StripeCustomerId)
                    .HasColumnName("stripe_customer_id");

                entity.Property(e => e.PriceId)
                    .HasColumnName("price_id");

                entity.Property(e => e.Status)
                    .HasColumnName("status");

                entity.Property(e => e.TierName)
                    .HasColumnName("tier_name");

                entity.Property(e => e.BillingInterval)
                    .HasColumnName("billing_interval");

                entity.Property(e => e.CurrentPeriodEnd)
                    .HasColumnName("current_period_end");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at");

                entity.HasIndex(e => e.UserId)
                    .HasDatabaseName("idx_sub_user_id");

                entity.HasIndex(e => e.StripeCustomerId)
                    .HasDatabaseName("idx_sub_customer_id");
            });
        }
    }
}