using gadgetmart_backend.Server.Data;
using gadgetmart_backend.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
//using Stripe.Climate;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{


    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;
    //private readonly StripeClient _stripe;
    private readonly string _secretKey;

    public PaymentController(IConfiguration config, ApplicationDbContext context)
    {
        //_config = config;
        //_stripe = new StripeClient(_config["Stripe:SecretKey"]);
        _secretKey = config["Stripe:SecretKey"];
        _context = context;

    }

    [HttpPost("create-checkout-session")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        StripeConfiguration.ApiKey = _secretKey;
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "payment",
                LineItems = request.Items.Select(item => new SessionLineItemOptions
                {
                    Quantity = item.Quantity,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "ngn",
                        UnitAmount = item.UnitPrice,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Name,
                            Images = new List<string> { item.Image}

                        }
                    }
                }).ToList(),
                SuccessUrl = request.SuccessUrl + "?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = request.CancelUrl
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);
            //Console.WriteLine("Stripe Key:" + StripeConfiguration.ApiKey);

            return Ok(new { url = session.Url });
        }
        catch (StripeException ex)
        {
            return BadRequest(new {error = ex.Message});
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message});
        }
        
    }
    [HttpPost("save-order")]
    public async Task<IActionResult> SaveOrder([FromBody] SaveOrderDto dto)
    {
        if (dto == null || dto.Items == null || dto.Items.Count == 0)
            return BadRequest(new { message = "Invalid order data" });
        StripeConfiguration.ApiKey = _secretKey;

        var sessionService = new SessionService();
        var stripeSession = await sessionService.GetAsync(dto.SessionId);

        bool isPaid = stripeSession.PaymentStatus == "paid" || stripeSession.PaymentStatus == "no_payment_required";


        long total = dto.Items.Sum(i => i.UnitPrice * i.Quantity);

        var order = new Order
        {
            CustomerName = dto.Name ?? "",
            CustomerEmail = dto.Email ?? "",
            City = dto.City ?? "",
            PostalCode = dto.PostalCode ?? "",
            StreetAddress = dto.StreetAddress ?? "",
            Country = dto.Country ?? "",
            TotalAmount = total,
            StripeSessionId = dto.SessionId ?? "",
            Paid = isPaid,
            Items = new List<OrderItem>()

        };
        //if (order == null)
        //    return BadRequest("order is null");

        //if (dto?.Items == null)
        //    return BadRequest("dto.Items is null");

        //if (order.Items == null)
        //    order.Items = new List<OrderItem>();


        if (dto.Items != null)
        {
            foreach (var item in dto.Items)
            {
                order.Items.Add(new OrderItem
                {
                    GadgetId = item.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Name = item.Name ?? ""
                });
            }
        }
     
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return Ok(new {message = "Order saved", orderId = order.OrderId});    
    }

    public class CheckoutItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }
    }

    public class CheckoutRequest
    {
        public List<CheckoutItem> Items { get; set; }
        public string SuccessUrl { get; set; }
        public string CancelUrl { get; set; }
    }

    public class SaveOderItemmDto
    {
        public int Id { get; set; }
        public int Quantity { get; set;}
        public string Name { get; set; }
        public long UnitPrice { get; set; }

    }

    public class SaveOrderDto
    {
        public string SessionId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string StreetAddress { get; set; }
        public string Country { get; set; }
        public List<SaveOderItemmDto> Items { get; set; }
    }
}