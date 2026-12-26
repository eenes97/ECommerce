using Microsoft.AspNetCore.Mvc;
using App.Data.Data;
using ECommerce.Web.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using App.Data.Entities;

namespace ECommerce.Web.Controllers
{
    public class OrderController(AppDbContext context) : Controller
    {

        // Sipariş Oluşturma
        [HttpGet]
        [Authorize(Roles = "buyer,seller")]
        public IActionResult Create()
        {
            // 1. Giriş yapan kullanıcının ID bilgisini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 2. Kullanıcının aktif olduğunu kontrol et
            var isActiveUser = context.Users.Any(u =>
                u.Id == userId && u.Enabled);

            if (!isActiveUser)
            {
                return Forbid();
            }

            // 3. Kullanıcının sepetindeki ürünleri getir
            var cartItems = context.CartItems
                .AsNoTracking()
                .Where(ci => ci.UserId == userId)
                .Select(ci => new OrderCreateItemViewModel
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                })
                .ToList();

            // 4. Sepet boşsa sipariş oluşturulamaz
            if (cartItems.Count == 0)
            {
                TempData["CartError"] =
                    "Sipariş oluşturmak için sepetinizde ürün bulunmalıdır.";

                return RedirectToAction("Edit", "Cart");
            }

            // 5. Sipariş ViewModel'ini oluştur
            var model = new OrderCreateViewModel
            {
                Items = cartItems
            };

            // 6. Sipariş oluşturma sayfasını göster
            return View(model);
        }


        [HttpPost]
        [Authorize(Roles = "buyer,seller")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderCreateViewModel model)
        {
            // 1. Giriş yapan kullanıcının ID'sini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 2. Kullanıcının aktif olduğunu doğrula
            var isActiveUser = context.Users.Any(u =>
                u.Id == userId && u.Enabled);

            if (!isActiveUser)
            {
                return Forbid();
            }

            // 3. Teslimat adresini doğrula
            var address = (model.Address ?? string.Empty).Trim();

            if (address.Length < 2 || address.Length > 250)
            {
                ModelState.AddModelError(
                    nameof(model.Address),
                    "Adres 2 ile 250 karakter arasında olmalıdır."
                );
            }

            // 4. Form geçersizse sepet bilgilerini tekrar yükle
            if (!ModelState.IsValid)
            {
                model.Items = context.CartItems
                    .AsNoTracking()
                    .Where(ci => ci.UserId == userId)
                    .Select(ci => new OrderCreateItemViewModel
                    {
                        ProductId = ci.ProductId,
                        ProductName = ci.Product.Name,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.Product.Price
                    })
                    .ToList();

                return View(model);
            }

            // 5. İşlemleri tek transaction içinde gerçekleştir
            using var transaction = context.Database.BeginTransaction(
                System.Data.IsolationLevel.Serializable
            );

            // 6. Sepetteki ürünleri yeniden veritabanından oku
            var cartItems = context.CartItems
                .AsNoTracking()
                .Where(ci => ci.UserId == userId)
                .Select(ci => new
                {
                    ci.Id,
                    ci.ProductId,
                    ci.Quantity,
                    ProductName = ci.Product.Name,
                    UnitPrice = ci.Product.Price
                })
                .ToList();

            // 7. Sepet boşsa sipariş oluşturma
            if (cartItems.Count == 0)
            {
                transaction.Rollback();

                TempData["CartError"] =
                    "Sipariş oluşturmak için sepetinizde ürün bulunmalıdır.";

                return RedirectToAction("Edit", "Cart");
            }

            // Hata durumunda View'da görüntülenecek bilgiler
            model.Items = cartItems.Select(ci =>
                new OrderCreateItemViewModel
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.ProductName,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice
                }).ToList();

            // 8. Stokları atomik olarak kontrol et ve azalt
            foreach (var item in cartItems)
            {
                var affectedRows = context.Products
                    .Where(p =>
                        p.Id == item.ProductId &&
                        p.Enabled &&
                        p.StockAmount >= item.Quantity &&
                        p.Price == item.UnitPrice)
                    .ExecuteUpdate(setters => setters
                        .SetProperty(
                            p => p.StockAmount,
                            p => (byte)(p.StockAmount - item.Quantity)
                        ));

                if (affectedRows != 1)
                {
                    transaction.Rollback();

                    ModelState.AddModelError(
                        "",
                        $"{item.ProductName} için stok veya fiyat değişmiş. " +
                        "Sepetinizi kontrol ediniz."
                    );

                    return View(model);
                }
            }

            // 9. Sipariş kaydını oluştur
            var now = DateTime.UtcNow;

            var order = new OrderEntity
            {
                UserId = userId,
                OrderCode = "ORD-" +
                    Guid.NewGuid().ToString("N").ToUpperInvariant(),
                Address = address,
                CreatedAt = now
            };

            context.Orders.Add(order);
            context.SaveChanges();

            // 10. Sipariş kalemlerini oluştur
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItemEntity
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    CreatedAt = now
                };

                context.OrderItems.Add(orderItem);
            }

            // 11. Kullanıcının sepetini temizle
            var cartRecords = context.CartItems
                .Where(ci => ci.UserId == userId)
                .ToList();

            context.CartItems.RemoveRange(cartRecords);

            // 12. Değişiklikleri kaydet
            context.SaveChanges();

            // 13. Transaction'ı tamamla
            transaction.Commit();

            // 14. Başarı mesajını oluştur
            TempData["OrderSuccess"] =
                "Siparişiniz başarıyla oluşturuldu.";

            // 15. Siparişlerim sayfasına yönlendir
            return RedirectToAction("MyOrders", "Profile");
        }




        // Sipariş Detayları
        [HttpGet("order/{id:int}/details")]
        [Authorize(Roles = "buyer,seller")]
        public IActionResult Details(int id)
        {
            // 1. Giriş yapan kullanıcının ID bilgisini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 2. Kullanıcının aktif olduğunu kontrol et
            var isActiveUser = context.Users.Any(u =>
                u.Id == userId && u.Enabled);

            if (!isActiveUser)
            {
                return Forbid();
            }

            // 3. Siparişi veritabanından getir
            var model = context.Orders
                .AsNoTracking()
                .Where(o =>
                    o.Id == id &&
                    o.UserId == userId)
                .Select(o => new OrderDetailsViewModel
                {
                    Id = o.Id,
                    OrderCode = o.OrderCode,
                    Address = o.Address,
                    CreatedAt = o.CreatedAt
                })
                .FirstOrDefault();

            // 4. Sipariş bulunamadıysa
            if (model is null)
            {
                return NotFound("Sipariş bulunamadı.");
            }

            // 5. Siparişe ait ürünleri getir
            model.Items = context.OrderItems
                .AsNoTracking()
                .Where(oi => oi.OrderId == model.Id)
                .OrderBy(oi => oi.Id)
                .Select(oi => new OrderDetailsItemViewModel
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                })
                .ToList();

            // 6. Sipariş detaylarını View'a gönder
            return View(model);
        }


    }
}