using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrontEndObjectAGI.Server.Models
{
    [Table("user_subscriptions", Schema = "billing")]
    public class UserSubscription
    {
        [Key]
        [Column("subscription_id")]
        [MaxLength(255)]
        public string SubscriptionId { get; set; } = string.Empty;

        [Required]
        [Column("user_id")]
        [MaxLength(255)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Column("stripe_customer_id")]
        [MaxLength(255)]
        public string StripeCustomerId { get; set; } = string.Empty;

        [Required]
        [Column("price_id")]
        [MaxLength(255)]
        public string PriceId { get; set; } = string.Empty;

        [Required]
        [Column("status")]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        [Required]
        [Column("tier_name")]
        [MaxLength(50)]
        public string TierName { get; set; } = string.Empty;

        [Required]
        [Column("billing_interval")]
        [MaxLength(20)]
        public string BillingInterval { get; set; } = string.Empty;

        [Required]
        [Column("current_period_end")]
        public DateTimeOffset CurrentPeriodEnd { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; }
    }
}