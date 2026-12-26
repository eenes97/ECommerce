
using App.Data.Data;
using ECommerce.Web.Models.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Web.Controllers;

[Authorize]
public class ProfileController(AppDbContext context) : Controller
{
    // Kullanıcı Bilgileri Görüntüleme
    [HttpGet]
    public IActionResult Details()
    {
        // 1. Giriş yapan kullanıcının ID bilgisini al
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Challenge();
        }

        // 2. Kullanıcı bilgilerini veritabanından getir
        var model = context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.Enabled)
            .Select(u => new ProfileDetailsViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                RoleName = u.Role.Name,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefault();

        // 3. Kullanıcı bulunamadıysa
        if (model is null)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        // 4. Bilgileri View'a gönder
        return View(model);
    }


    // Kullanıcı Bilgileri Güncelleme
    [HttpGet]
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

        // 2. Kullanıcı bilgilerini veritabanından getir
        var model = context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.Enabled)
            .Select(u => new ProfileEditViewModel
            {
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            })
            .FirstOrDefault();

        // 3. Kullanıcı bulunamadıysa
        if (model is null)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        // 4. Kullanıcı bilgilerini View'a gönder
        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ProfileEditViewModel model)
    {
        // 1. Form doğrulamasını kontrol et
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 2. Giriş yapan kullanıcının ID bilgisini al
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Challenge();
        }

        // 3. Kullanıcıyı veritabanında bul
        var user = context.Users.FirstOrDefault(u =>
            u.Id == userId && u.Enabled);

        if (user is null)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        // 4. Formdan gelen bilgileri düzenle
        var firstName = model.FirstName.Trim();
        var lastName = model.LastName.Trim();
        var email = model.Email.Trim();

        // 5. E-posta adresi başka kullanıcıda var mı?
        var emailExists = context.Users.Any(u =>
            u.Email == email && u.Id != userId);

        if (emailExists)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor."
            );

            return View(model);
        }

        // 6. Kullanıcı bilgilerini güncelle
        user.FirstName = firstName;
        user.LastName = lastName;
        user.Email = email;

        // 7. Değişiklikleri veritabanına kaydet
        context.SaveChanges();

        // 8. Başarı mesajı oluştur
        TempData["Success"] =
            "Profil bilgileriniz başarıyla güncellendi.";

        // 9. Profil detay sayfasına yönlendir
        return RedirectToAction("Details", "Profile");
    }




    [HttpGet]
    public IActionResult MyOrders()
    {
        // 1. Giriş yapan kullanıcının ID bilgisini al
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Challenge();
        }

        // 2. Kullanıcının siparişlerini veritabanından getir
        var orders = context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new ProfileMyOrdersViewModel
            {
                Id = o.Id,
                OrderCode = o.OrderCode,
                CreatedAt = o.CreatedAt,

                // Siparişteki toplam ürün adedi
                TotalQuantity = context.OrderItems
                    .Where(oi => oi.OrderId == o.Id)
                    .Sum(oi => (int)oi.Quantity),

                // Siparişin toplam tutarı
                TotalAmount = context.OrderItems
                    .Where(oi => oi.OrderId == o.Id)
                    .Sum(oi => oi.Quantity * oi.UnitPrice)
            })
            .ToList();

        // 3. Sipariş listesini View'a gönder
        return View(orders);
    }



    // Satıcı Kendi Ürünlerini Listeleme
    [HttpGet]
    [Authorize(Roles = "seller")]
    public IActionResult MyProducts()
    {
        // 1. Giriş yapan kullanıcının ID bilgisini al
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

        // 3. Satıcının ürünlerini veritabanından getir
        var products = context.Products
            .AsNoTracking()
            .Where(p => p.SellerId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProfileMyProductsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                Price = p.Price,
                StockAmount = p.StockAmount,
                Enabled = p.Enabled,
                CreatedAt = p.CreatedAt
            })
            .ToList();

        // 4. Ürün listesini View'a gönder
        return View(products);
    }

}
