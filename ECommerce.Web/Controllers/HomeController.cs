using System.Security.Claims;
using ECommerce.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
using App.Data.Data;
using ECommerce.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ECommerce.Web.Controllers
{
    public class HomeController(AppDbContext context) : Controller
    {
        // Anasayfa



        [HttpGet]
        public IActionResult Index()
        {
            var products = context.Products
                .AsNoTracking()
                .Where(p => p.Enabled)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProductListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    StockAmount = p.StockAmount,
                    Enabled = p.Enabled,

                    ImageUrl = context.ProductImages
                        .Where(pi => pi.ProductId == p.Id)
                        .OrderBy(pi => pi.Id)
                        .Select(pi => pi.Url)
                        .FirstOrDefault()
                })
                .ToList();

            return View(products);
        }


        /* public IActionResult Index()
         {
             // Kullanıcı giriş yapmış mı?
             bool isAuthenticated =
                 User.Identity?.IsAuthenticated ?? false;

             if (isAuthenticated)
             {
                 // Kullanıcının ID bilgisini al
                 string? userId =
                     User.FindFirstValue(ClaimTypes.NameIdentifier);

                 // Kullanıcının adını al
                 string? userName = User.Identity?.Name;

                 // Bilgileri Visual Studio Output penceresine yaz
                 System.Diagnostics.Debug.WriteLine(
                     $"Kullanıcı giriş yaptı. ID: {userId}, Ad: {userName}"
                 );
             }
             else
             {
                 System.Diagnostics.Debug.WriteLine(
                     "Kullanıcı giriş yapmamış."
                 );
             }

             return View();
         } */


        // Hakkımızda
        [Route("about-us")]
        public IActionResult AboutUs()
        {
            return View();
        }

        // İletişim
        public IActionResult Contact()
        {
            return View();
        }

        // Ürün Listeleme


        public IActionResult Listing()
        {
            var products = context.Products
                .AsNoTracking()
                .Where(p => p.Enabled)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProductListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    StockAmount = p.StockAmount,
                    Enabled = p.Enabled
                })
                .ToList();

            var model = new ListingViewModel
            {
                Products = products
            };

            return View(model);
        }



        // Ürün Görüntüleme


        [HttpGet]
        [Route("product/{categoryName}-{title}-{id:int}/details")]
        public IActionResult ProductDetail(
            string categoryName,
            string title,
            int id)
        {
            var product = context.Products
                .AsNoTracking()
                .Where(p => p.Id == id && p.Enabled)
                .Select(p => new ProductDetailViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Details = p.Details,
                    StockAmount = p.StockAmount,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    Enabled = p.Enabled
                })
                .FirstOrDefault();

            if (product is null)
            {
                return NotFound("Ürün bulunamadı.");
            }

            // Ürüne ait görselleri veritabanından getir
            product.ImageUrls = context.ProductImages
                .AsNoTracking()
                .Where(pi => pi.ProductId == product.Id)
                .OrderBy(pi => pi.Id)
                .Select(pi => pi.Url)
                .ToList();


            // Ürüne ait onaylanmış yorumları getir
            product.Comments = context.ProductComments
                .AsNoTracking()
                .Where(c => c.ProductId == product.Id && c.IsConfirmed)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ProductCommentViewModel
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    Text = c.Text,
                    StarCount = c.StarCount,
                    CreatedAt = c.CreatedAt
                })
                .ToList();


            return View(product);
        }



        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                            ?? HttpContext.TraceIdentifier
            });
        }
    }
}
