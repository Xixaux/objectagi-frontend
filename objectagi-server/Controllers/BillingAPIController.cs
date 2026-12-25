using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Stripe;

namespace FrontEndObjectAGI.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public BillingController(IConfiguration configuration)
        {
            _configuration = configuration;
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CheckoutRequest request)
        {
            if (string.IsNullOrEmpty(request.PriceId))
            {
                request.PriceId = _configuration["Stripe:MonthlyPriceId"];
            }

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                LineItems = new List<Stripe.Checkout.SessionLineItemOptions>
                {
                    new Stripe.Checkout.SessionLineItemOptions
                    {
                        Price = request.PriceId,
                        Quantity = 1,
                    },
                },
                Mode = "subscription",
                SuccessUrl = _configuration["Stripe:SuccessUrl"],
                CancelUrl = _configuration["Stripe:CancelUrl"],
                ClientReferenceId = request.UserId?.ToString()
            };

            var service = new Stripe.Checkout.SessionService();
            Stripe.Checkout.Session session = await service.CreateAsync(options);

            return Ok(new { url = session.Url });
        }

        [Authorize]
        [HttpGet("subscription")]
        public Task<IActionResult> GetCurrentUserSubscription()
        {
            string? userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")
                ?? User.FindFirstValue("userId")
                ?? User.FindFirstValue("uid");

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Task.FromResult<IActionResult>(
                    Unauthorized(new { message = "Authenticated user ID claim not found in token." })
                );
            }

            return GetSubscriptionByUserId(userId);
        }

        [HttpGet("subscription/{userId}")]
        public Task<IActionResult> GetSubscription(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Task.FromResult<IActionResult>(
                    BadRequest(new { message = "UserId is required." })
                );
            }

            return GetSubscriptionByUserId(userId);
        }

        private async Task<IActionResult> GetSubscriptionByUserId(string userId)
        {
            string connectionString = _configuration.GetConnectionString("BillingConnection")
                ?? _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Database connection string is not configured.");

            const string sql = @"
                SELECT
                    subscription_id,
                    user_id,
                    stripe_customer_id,
                    price_id,
                    status,
                    tier_name,
                    billing_interval,
                    current_period_end,
                    created_at
                FROM billing.user_subscriptions
                WHERE user_id = @user_id
                ORDER BY
                    CASE WHEN status IN ('active', 'trialing') THEN 0 ELSE 1 END,
                    updated_at DESC,
                    current_period_end DESC
                LIMIT 1;";

            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@user_id", userId);

            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return Ok(new
                {
                    hasSubscription = false,
                    userId,
                    tier = "free",
                    status = "none",
                    billingInterval = (string?)null,
                    currentPeriodEnd = (DateTimeOffset?)null,
                    createdAt = (DateTimeOffset?)null
                });
            }

            return Ok(new
            {
                hasSubscription = true,
                subscriptionId = reader.GetString(0),
                userId = reader.GetString(1),
                stripeCustomerId = reader.GetString(2),
                priceId = reader.GetString(3),
                status = reader.GetString(4),
                tier = reader.GetString(5),
                billingInterval = reader.GetString(6),
                currentPeriodEnd = reader.GetFieldValue<DateTimeOffset>(7),
                createdAt = reader.GetFieldValue<DateTimeOffset>(8)
            });
        }
    }

    public class CheckoutRequest
    {
        public string UserId { get; set; }
        public string PriceId { get; set; }
    }
}