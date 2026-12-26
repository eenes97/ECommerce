using App.Data.Data;
using ECommerce.Admin.Models.Comment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Admin.Controllers;

[Authorize(Roles = "admin")]
public class CommentController(AppDbContext context) : Controller
{

    // Ürün Yorumlarını Listeleme
    [HttpGet]
    [Authorize(Roles = "admin")]
    public IActionResult List()
    {
        // 1. Yorumları veritabanından getir
        var comments = context.ProductComments
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CommentListItemViewModel
            {
                Id = c.Id,

                ProductId = c.ProductId,
                ProductName = c.Product.Name,

                UserId = c.UserId,
                UserEmail = c.User.Email,

                Text = c.Text,
                StarCount = c.StarCount,

                IsConfirmed = c.IsConfirmed,
                CreatedAt = c.CreatedAt
            })
            .ToList();

        // 2. Liste ViewModel'ini oluştur
        var model = new CommentListViewModel
        {
            Comments = comments
        };

        // 3. ViewModel'i sayfaya gönder
        return View(model);
    }



    // Ürün Yorumu Onaylama
    [HttpPost]
    [Authorize(Roles = "admin")]
    [ValidateAntiForgeryToken]
    public IActionResult Approve(int id)
    {
        // 1. Yorumu veritabanından getir
        var comment = context.ProductComments
            .FirstOrDefault(c => c.Id == id);

        // 2. Yorum bulunamadıysa
        if (comment is null)
        {
            return NotFound("Yorum bulunamadı.");
        }

        // 3. Yorum daha önce onaylanmış mı?
        if (comment.IsConfirmed)
        {
            TempData["CommentError"] =
                "Bu yorum zaten onaylanmış.";

            return RedirectToAction(nameof(List));
        }

        // 4. Yorumu onayla
        comment.IsConfirmed = true;

        // 5. Değişikliği SQL Server'a kaydet
        context.SaveChanges();

        // 6. Başarı mesajı oluştur
        TempData["CommentSuccess"] =
            "Yorum başarıyla onaylandı.";

        // 7. Yorum listesine geri dön
        return RedirectToAction(nameof(List));
    }

}
