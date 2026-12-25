using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace FrontEndObjectAGI.Server.Controllers
{
    [ApiController]
    [Route("api/billing/webhook")]
    public class WebhookController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly string _webhookSecret;

        public WebhookController(IConfiguration configuration)
        {
            _configuration = configuration;
            _webhookSecret = _configuration["Stripe:WebhookSecret"] ?? string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> HandleStripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            try
            {
                var stripeEvent = Stripe.EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _webhookSecret
                );

                if (stripeEvent.Type == "checkout.session.completed")
                {
                    var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                    if (session != null && session.Mode == "subscription")
                    {
                        var userId = session.ClientReferenceId;
                        var customerId = session.CustomerId;
                        var subscriptionId = session.SubscriptionId;

                        // Fetch full subscription details from Stripe to get price & period
                        var subService = new Stripe.SubscriptionService();
                        var subscription = await subService.GetAsync(subscriptionId);
                        var priceId = subscription.Items.Data[0].Price.Id;

                        // Map priceId to your tiers
                        string tier = priceId.Contains("UbCV") ? "enterprise" : "professional";
                        string interval = subscription.Items.Data[0].Price.Recurring?.Interval ?? "month";

                        Console.WriteLine($"Webhook processed: User {userId} subscribed to {tier} ({interval})");
                    }
                }
                else if (stripeEvent.Type == "customer.subscription.updated" || stripeEvent.Type == "customer.subscription.deleted")
                {
                    var subscription = stripeEvent.Data.Object as Stripe.Subscription;
                    // Handle renewals, status changes, or cancellations here
                }

                return Ok();
            }
            catch (Stripe.StripeException e)
            {
                return BadRequest(new { error = e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { error = e.Message });
            }
        }
    }
}