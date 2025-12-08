// WebhookController.cs
using Stripe.Checkout;
using gadgetmart_backend.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using System.IO;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ApplicationDbContext _context;

    public WebhookController(IConfiguration config, ApplicationDbContext context)
    {
        _config = config;
        _context = context;
    }


// inside PaymentController (or create new controller)
[HttpPost("stripe")]
public async Task<IActionResult> StripeWebhook()
{
    // read raw body
    var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    var stripeSignature = Request.Headers["Stripe-Signature"].ToString();

    // get signing secret from config or env
    var webhookSecret = _config["Stripe:WebhookSecret"] ?? Environment.GetEnvironmentVariable("STRIPE_WEBHOOK_SECRET");
    if (string.IsNullOrEmpty(webhookSecret))
        return BadRequest("Webhook secret not configured.");

    Stripe.Event stripeEvent;
    try
    {
        stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, webhookSecret);
    }
    catch (StripeException e)
    {
        // invalid signature
        return BadRequest(new { error = $"Webhook signature verification failed: {e.Message}" });
    }

    // Use fully qualified constants to avoid name resolution issues
    if (stripeEvent.Type == "checkout.session.completed")
    {
        var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
        if (session != null)
        {
            var stripeSessionId = session.Id; // "cs_test_..."
                Console.WriteLine($"Webhook SessionId: {stripeSessionId}");
            // find order by StripeSessionId and mark paid
            var order = await _context.Orders
                        .Include(o => o.Items)
                        .FirstOrDefaultAsync(o => o.StripeSessionId == stripeSessionId);
                Console.WriteLine($"DB order found: {order?.OrderId}");
                Console.WriteLine($"Oder paid Before: {order?.Paid}");

            if (order != null)
            {
                // prevent double-processing: check Paid flag
                if (order != null && !order.Paid)
                {
                    order.Paid = true;
                    await _context.SaveChangesAsync();
                        // TODO: notify shipping, email, etc.
                        Console.WriteLine("Order marked as paid");
                }
            }
            else
            {
                // Optional: log missing order so you can reconcile
            }
        }
    }
    
    // Return 200 OK to Stripe
    return Ok();
}
}