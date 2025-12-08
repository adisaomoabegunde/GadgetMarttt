using gadgetmart_backend.Server.Data;
using gadgetmart_backend.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace gadgetmart_backend.Server.Controllers
{
    [Route("api/gadgetmart")]
    [ApiController]
    public class GadgetMartController(SignInManager<User> sm, UserManager<User> um, ApplicationDbContext context) : ControllerBase
    {
        //private readonly ApplicationDbContext _context;


        private readonly ApplicationDbContext _context = context;
        private readonly SignInManager<User> signInManager = sm;
        private readonly UserManager<User> userManager = um;






        [HttpPost("register")]

        public async Task<ActionResult> RegisterUser(User user)
        {
            //string message = "";
            IdentityResult result = new();
            try
            {
                User user_ = new User()
                {
                    Name = user.Name,
                    Email = user.Email,
                    UserName = user.UserName,
                };
                result = await userManager.CreateAsync(user_, user.PasswordHash);

                if (!result.Succeeded)
                {
                    return BadRequest(result);

                }
                //message = "Registered Successfully.";

            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong please try again. " + ex.Message);
            }
            return Ok(new { message = "Registered Successfully", result = result });
        }

        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin(Login login)
        {
            try
            {
                string adminEmail = "admin@gadgetmart.com";
                string adminPassword = "Admin@123";

                if (login == null || string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                {
                    return BadRequest(new { message = "Email and password are required." });
                }

                if (login.Email.ToLower() != adminEmail.ToLower() || login.Password != adminPassword)
                {
                    return Unauthorized(new { message = "Access Denied: Invalid admin credentials" });
                }

                var user = await userManager.FindByEmailAsync(adminEmail);
                if (user == null)
                {
                    return Unauthorized(new { message = "Admin account not found" });
                }

                await signInManager.SignInAsync(user, isPersistent: login.Remember);

                user.Lastlogin = DateTime.Now;
                await userManager.UpdateAsync(user);

                return Ok(new { message = "Admin login successfully" });

            }
            catch (Exception ex) { 
                return BadRequest(new {message = "Something went wrong: " + ex.Message});
            }


        }

        [HttpPost("login")]

        public async Task<ActionResult> LoginUser(Login login)
        {
            //string message = "";
            try
            {
                User user_ = await userManager.FindByEmailAsync(login.Email);
                if (user_ != null)
                {
                    login.Username = user_.UserName;
                    if (!user_.EmailConfirmed)
                    {
                        user_.EmailConfirmed = true;
                    }


                    var result = await signInManager.PasswordSignInAsync(user_, login.Password, login.Remember, false);

                    if (!result.Succeeded)
                    {
                        return Unauthorized(new { message = "Check your login credentials and try again" });

                    }
                    user_.Lastlogin = DateTime.Now;
                    var updateResult = await userManager.UpdateAsync(user_);
                }
                else
                {
                    return BadRequest(new { message = "Please check your credentials and try again. " });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went wrong please try again. " + ex.Message });
            }
            return Ok(new { message = "Login Successful. " });
        }

        [HttpGet("logout"), Authorize]

        public async Task<ActionResult> LogoutUser()
        {

            try
            {
                await signInManager.SignOutAsync();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went wrong, please try again. " + ex.Message });
            }

            return Ok(new { message = "You have successfully logged out" });
        }

        //[HttpGet("admin"), Authorize]

        //public ActionResult AdminPage()
        //{
        //    string[] partners = { "Raja", "Bill Gates", "Elon Musk", "Taylor Swift", "Jeff Bezoss", "Mark Zuckerberg", "Joe Biden", "Puttin" };

        //    return Ok(new { trustedPartners = partners });
        //}

        [HttpGet("home/{email}"), Authorize]

        public async Task<ActionResult> HomePage(string email)
        {
            User userInfo = await userManager.FindByEmailAsync(email);
            if (userInfo == null)
            {
                return BadRequest(new { message = "Something went wrong, please try again." });
            }
            return Ok(new { userInfo = userInfo });
        }

        [HttpGet("xhtlekd")]

        public async Task<ActionResult> CheckUser()
        {

            User currentuser = new();

            try
            {
                var user_ = HttpContext.User;
                var principals = new ClaimsPrincipal(user_);
                var result = signInManager.IsSignedIn(principals);
                if (result)
                {
                    currentuser = await signInManager.UserManager.GetUserAsync(principals);
                }
                else
                {
                    return Forbid();
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went wrong please try again. " + ex.Message });
            }

            return Ok(new { message = "Logged in", user = currentuser });
        }

    
        [HttpPost("insertgadget")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateGadget([FromForm] AddGadgetDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid data");
            var gadget = new Gadget
            {
                CategoryId = dto.CategoryId,
                Description = dto.Description,
                Brand = dto.Brand,
                price = dto.price,
                StockQuantity = dto.StockQuantity,
                //Images = dto.ImageUrls?.Select(url => new GadgetImage { ImageUrl = url }).ToList(),
            };
            _context.Gadgets.Add(gadget);
            await _context.SaveChangesAsync();

            if (dto.ImageUrls != null && dto.ImageUrls.Count > 0)
            {
                foreach (var image in dto.ImageUrls)
                {
                    var fileName = Path.GetFileNameWithoutExtension(image.FileName)
                        + "_" + Guid.NewGuid().ToString("N")
                        + Path.GetExtension(image.FileName);

                    var filePath = Path.Combine("wwwroot/images", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                    var imageUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}";

                    //Create GadgetImage entry
                    var gadgetImage = new GadgetImage
                    {
                        ImageUrl = imageUrl,
                        GadgetId = gadget.GadgetId
                    };

                    _context.GadgetImages.Add(gadgetImage);
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Gadget added successfully", GadgetId = gadget.GadgetId });

        }

        [HttpGet("getGadget")]

        public async Task<ActionResult<IEnumerable<GetGadgetDto>>> GetAllGadgets()
        {
            var gadgets = await _context.Gadgets
                //.Include(g => g.CategoryId)
                .Include(g => g.Images)
                .Select(g => new GetGadgetDto
                {
                    GadgetId = g.GadgetId,
                    CategoryId = g.CategoryId,
                    Description = g.Description,
                    Brand = g.Brand,
                    Price = g.price,
                    StockQuantity = g.StockQuantity,
                    ImageUrls = g.Images.Select(i => i.ImageUrl).ToList()
                })
                .ToListAsync();
            return Ok(gadgets);

        }
        [HttpGet("getgadget/{id}")]
        public async Task<IActionResult> GetGadgetById(int id)
        {
            var gadget = await _context.Gadgets
                .Include(g => g.Images)
                .Where(g => g.GadgetId == id)
                .Select(g => new
                {
                    g.GadgetId,
                    g.Description,
                    g.Brand,
                    g.price,
                    g.StockQuantity,
                    ImageUrls = g.Images.Select(img => img.ImageUrl).ToList()
                })
                .FirstOrDefaultAsync();
            if (gadget == null)
                return NotFound(new { message = "Gadget not found." });

            return Ok(gadget);
        }

        [HttpPut("Updategadget/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateGadget(int id, [FromForm] UpdateGadgetdto updateGadgetdto)
        {
            var existingGadget = await _context.Gadgets.FindAsync(id);

            //var gadget = _context.Gadgets.Find(id);
            if (existingGadget == null) {
                return NotFound("Gadget not found");
            }
            existingGadget.Brand = updateGadgetdto.Brand;
            existingGadget.Description = updateGadgetdto.Description;
            existingGadget.price = updateGadgetdto.price;
            existingGadget.StockQuantity = updateGadgetdto.StockQuantity;
            existingGadget.CategoryId = updateGadgetdto.CategoryId;

            if (updateGadgetdto.ImageUrls != null && updateGadgetdto.ImageUrls.Count > 0)
            {
                foreach (var image in updateGadgetdto.ImageUrls)
                {
                    var fileName = Path.GetFileNameWithoutExtension(image.FileName)
                        + "_" + Guid.NewGuid().ToString("N")
                        + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine("wwwroot/images", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                    var imageUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}";

                    var gadgetImage = new GadgetImage
                    {
                        ImageUrl = imageUrl,
                        GadgetId = existingGadget.GadgetId
                    };
                    _context.GadgetImages.Add(gadgetImage);
                }
            }
            await _context.SaveChangesAsync();
            return Ok (new {message = "Gadget updated successfully" });


        }

      
        [HttpDelete("Deletegadget/{id}")]
        public async Task<IActionResult> DeleteGadget(int id)
        {
            var gadget = await _context.Gadgets
                .FirstOrDefaultAsync(g => g.GadgetId == id);

            if (gadget == null)
                return NotFound($"Gadget with ID {id} not found");

            // Delete related images
            var images = _context.GadgetImages.Where(i => i.GadgetId == id).ToList();
            _context.GadgetImages.RemoveRange(images);

            _context.Gadgets.Remove(gadget);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Gadget deleted successfully" });
        }
        //[HttpDelete("Deletegadget/{id}")]
        //public async Task<IActionResult> DeleteGadget(int id)
        //{
        //    var allIds = await _context.Gadgets.Select(g => g.GadgetId).ToListAsync();
        //    Console.WriteLine("Existing IDs in DB: " + string.Join(", ", allIds));

        //    var gadget = await _context.Gadgets.FirstOrDefaultAsync(g => g.GadgetId == id);
        //    if (gadget == null)
        //        return NotFound($"Gadget with ID {id} not found. Existing IDs: {string.Join(", ", allIds)}");

        //    var images = _context.GadgetImages.Where(i => i.GadgetId == id).ToList();
        //    _context.GadgetImages.RemoveRange(images);
        //    _context.Gadgets.Remove(gadget);
        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Gadget deleted successfully" });
        //}

        [HttpPost("InsertCategory")]
        public async Task<IActionResult> CreateCategory([FromBody] AddCategorydto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.CategoryName))
                return BadRequest("Invalid category data");
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                //Gadgets = dto.Gadgets.Select(g => new Gadget { GadgetId = g }).ToList(),
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new {message = "Category added successfully", category.CategoryId});

        }

        [HttpGet("GetCategory")]

        public async Task<IActionResult>  GetAllCategory()
        {
            var category = await _context.Categories
                .Select(c => new GetCategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToListAsync();
            return Ok(category);
        }

        [HttpGet("getcategory/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _context.Categories
                .Where(c => c.CategoryId == id)
                .Select(c => new GetCategoryDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Gadgets = c.Gadgets.Select(g=> new GetGadgetDto
                    {
                        GadgetId = g.GadgetId,
                        Brand = g.Brand,
                        Description = g.Description,
                        Price = g.price,
                        StockQuantity = g.StockQuantity,
                        ImageUrls = g.Images.Select(i => i.ImageUrl).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync();
            if (category == null)
                return NotFound(new { message = "Category not found." });
            return Ok(category);
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) 
                return NotFound("Category not found");
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category deleted successfully" });
        }

        [HttpGet("GetOrders")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            var result = orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                StripeSessionId = o.StripeSessionId,
                CustomerName = o.CustomerName,
                CustomerEmail = o.CustomerEmail,
                City = o.City,
                PostalCode = o.PostalCode,
                StreetAddress = o.StreetAddress,
                Country = o.Country,
                CreatedAt = o.CreatedAt,
                Paid = o.Paid,
                TotalAmountKobo = o.TotalAmount,
                TotalAmountNaira = o.TotalAmount / 100m,
                items = o.Items.Select(i=> new OrderItemDto
                {
                    OrderItemId = i.OrderItemId,
                    GadgetId = i.GadgetId,
                    Name =  i.Name,
                    Quantity = i.Quantity,
                    UnitPriceKobo = i.UnitPrice,
                    UnitPriceNaira = i.UnitPrice / 100m
                }).ToList()
            });
            return Ok(result);
        }

        [HttpGet("GetStats")]
        public async Task<ActionResult<OrderStatsDto>> GetStats()
        {
            var now = DateTime.UtcNow;
            var weekAgo = now.AddDays(-7);
            var monthAgo = now.AddDays(-30);
            var yearAgo = now.AddDays(-365);

            var query = _context.Orders.AsQueryable();

            var totalOrders = await query.CountAsync();
            var totalRevenueKobo = totalOrders == 0 ? 0 : await query.SumAsync(o => o.TotalAmount);

            var weekOrders = query.Where(o => o.CreatedAt >= weekAgo);
            var monthOrders = query.Where(o => o.CreatedAt >= monthAgo);
            var yearOrders = query.Where(o => o.CreatedAt >= yearAgo);

            var stats = new OrderStatsDto
            {
                TotalOrders = totalOrders,
                TotalRevenueNaira = totalRevenueKobo / 100m,

                Orderslast7Days = await weekOrders.CountAsync(),
                RevenueLast7Days = (await weekOrders.SumAsync(o=> o.TotalAmount)) /100m,

                OrdersLast30Days = await monthOrders.CountAsync(),
                RevenueLast30Days = (await monthOrders.SumAsync(o=> o.TotalAmount)) /100m,

                OrdersLast365Days = await yearOrders.CountAsync(),
                RevenueLast365Days = (await yearOrders.SumAsync(o=> o.TotalAmount)) /100m,
            };
            return Ok(stats);
        }
    }
}
