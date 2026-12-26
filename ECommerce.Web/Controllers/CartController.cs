using App.Data.Data;
using App.Data.Entities;
using ECommerce.Web.Models.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Controllers
{
    public class CartController(AppDbContext context) : Controller
    {

        [HttpPost]
        [Authorize(Roles = "buyer,seller")]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(CartAddProductViewModel model)
        {
            // 1. Form doğrulaması
            if (!ModelState.IsValid)
            {
                TempData["CartError"] =
                    "Geçersiz ürün veya miktar bilgisi.";

                return RedirectToAction("Edit");
            }

            // 2. Giriş yapan kullanıcının ID'sini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 3. Kullanıcının aktif olduğunu doğrula
            var isActiveUser = context.Users.Any(u =>
                u.Id == userId && u.Enabled);

            if (!isActiveUser)
            {
                return Forbid();
            }

            // 4. Ürünü veritabanında bul
            var product = context.Products.FirstOrDefault(p =>
                p.Id == model.ProductId && p.Enabled);

            if (product is null)
            {
                TempData["CartError"] =
                    "Ürün bulunamadı veya satışta değil.";

                return RedirectToAction("Edit");
            }

            // 5. Kullanıcının sepetinde ürün var mı?
            var cartItem = context.CartItems.FirstOrDefault(ci =>
                ci.UserId == userId &&
                ci.ProductId == model.ProductId);

            // 6. Sepete eklendikten sonraki toplam miktar
            int currentQuantity = cartItem is null
                ? 0
                : cartItem.Quantity;

            int newQuantity = currentQuantity + model.Quantity;

            // 7. Stok ve miktar kontrolü
            if (newQuantity > product.StockAmount ||
                newQuantity > byte.MaxValue)
            {
                TempData["CartError"] =
                    "İstenen miktar mevcut stok miktarını aşıyor.";

                return RedirectToAction("Edit");
            }

            // 8. Ürün sepette yoksa yeni kayıt oluştur
            if (cartItem is null)
            {
                var newCartItem = new CartItemEntity
                {
                    UserId = userId,
                    ProductId = product.Id,
                    Quantity = (byte)newQuantity,
                    CreatedAt = DateTime.UtcNow
                };

                context.CartItems.Add(newCartItem);
            }
            else
            {
                // 9. Ürün zaten sepetteyse miktarı güncelle
                cartItem.Quantity = (byte)newQuantity;
            }

            // 10. Değişiklikleri veritabanına kaydet
            context.SaveChanges();

            // 11. Başarı mesajı
            TempData["CartSuccess"] =
                "Ürün başarıyla sepete eklendi.";

            return RedirectToAction("Edit");
        }



        // Sepeti görüntüleme / düzenleme
        [HttpGet]
        [Authorize(Roles = "buyer,seller")]
        public IActionResult Edit()
        {
            // 1. Giriş yapan kullanıcının ID bilgisini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 2. Kullanıcının aktif olup olmadığını kontrol et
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
                .OrderBy(ci => ci.Id)
                .Select(ci => new CartEditItemViewModel
                {
                    Id = ci.Id,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    UnitPrice = ci.Product.Price,
                    Quantity = ci.Quantity,
                    StockAmount = ci.Product.StockAmount,
                    Enabled = ci.Product.Enabled
                })
                .ToList();

            // 4. Sepet ViewModel'ini oluştur
            var model = new CartEditViewModel
            {
                Items = cartItems
            };

            // 5. Sepet bilgilerini View'a gönder
            return View(model);
        }


        [HttpPost]
        [Authorize(Roles = "buyer,seller")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CartEditQuantityViewModel model)
        {
            // 1. Form doğrulamasını kontrol et
            if (!ModelState.IsValid)
            {
                TempData["CartError"] =
                    "Geçersiz ürün veya miktar bilgisi.";

                return RedirectToAction("Edit");
            }

            // 2. Giriş yapan kullanıcının ID'sini al
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Challenge();
            }

            // 3. Kullanıcının aktif olduğunu kontrol et
            var isActiveUser = context.Users.Any(u =>
                u.Id == userId && u.Enabled);

            if (!isActiveUser)
            {
                return Forbid();
            }

            // 4. Sepet kaydını bul
            var cartItem = context.CartItems.FirstOrDefault(ci =>
                ci.Id == model.CartItemId &&
                ci.UserId == userId);

            if (cartItem is null)
            {
                TempData["CartError"] =
                    "Sepetinizde böyle bir ürün bulunamadı.";

                return RedirectToAction("Edit");
            }

            // 5. İlgili ürünü veritabanından getir
            var product = context.Products.FirstOrDefault(p =>
                p.Id == cartItem.ProductId &&
                p.Enabled);

            if (product is null)
            {
                TempData["CartError"] =
                    "Ürün bulunamadı veya satışta değil.";

                return RedirectToAction("Edit");
            }

            // 6. Stok miktarını kontrol et
            if (model.Quantity > product.StockAmount)
            {
                TempData["CartError"] =
                    "İstenen miktar mevcut stok miktarını aşıyor.";

                return RedirectToAction("Edit");
            }

            // 7. Sepetteki ürün miktarını güncelle
            cartItem.Quantity = (byte)model.Quantity;

            // 8. Değişiklikleri veritabanına kaydet
            context.SaveChanges();

            // 9. Başarı mesajı oluştur
            TempData["CartSuccess"] =
                "Sepetinizdeki ürün miktarı başarıyla güncellendi.";

            // 10. Sepet sayfasına yönlendir
            return RedirectToAction("Edit");
        }




        // Sepetten Ürün Silme
        [HttpPost]
        [Authorize(Roles = "buyer,seller")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(int id)
        {
            // 1. Giriş yapan kullanıcının ID'sini al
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

            // 3. Silinecek sepet kaydını bul
            var cartItem = context.CartItems.FirstOrDefault(ci =>
                ci.Id == id &&
                ci.UserId == userId);

            // 4. Sepet kaydı bulunamadıysa
            if (cartItem is null)
            {
                TempData["CartError"] =
                    "Sepetinizde böyle bir ürün bulunamadı.";

                return RedirectToAction("Edit");
            }

            // 5. Ürünü sepetten kaldır
            context.CartItems.Remove(cartItem);

            // 6. Değişiklikleri veritabanına kaydet
            context.SaveChanges();

            // 7. Başarı mesajı oluştur
            TempData["CartSuccess"] =
                "Ürün sepetinizden başarıyla kaldırıldı.";

            // 8. Sepet sayfasına yönlendir
            return RedirectToAction("Edit");
        }


        // Sepeti tamamen temizleme
        public IActionResult Clear()
        {
            // İleride burada sepet temizlenecek.
            return RedirectToAction("Edit");
        }
    }
}