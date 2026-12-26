using Microsoft.AspNetCore.Authorization;
using App.Data.Data;
using App.Data.Entities;
using ECommerce.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Admin.Controllers;

[Authorize(Roles = "admin")]
public class ProductController(AppDbContext context) : Controller
{
    // Ürün Silme - HTTP GET
    [HttpGet]
    [Route("product/{id}/delete")]
    public IActionResult Delete(int id)
    {
        // Ürünü kategorisiyle birlikte getir
        var product = context.Set<ProductEntity>()
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);

        // Ürün bulunamazsa 404 döndür
        if (product is null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        // Entity -> ViewModel dönüşümü
        var model = new ProductDeleteViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Details = product.Details,
            StockAmount = product.StockAmount,
            CategoryName = product.Category.Name,
            Enabled = product.Enabled
        };

        return View(model);
    }


    [HttpPost]
    [ActionName("Delete")]
    [Route("product/{id}/delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteProduct(int id)
    {
        // Silinecek ürünü bul
        var product = context.Products
            .FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        // Ürüne bağlı kayıtları kontrol et
        bool hasComments = context.ProductComments
            .Any(pc => pc.ProductId == id);

        bool hasCartItems = context.CartItems
            .Any(ci => ci.ProductId == id);

        bool hasOrderItems = context.OrderItems
            .Any(oi => oi.ProductId == id);

        // İlişkili kayıt varsa silme işlemini engelle
        if (hasComments || hasCartItems || hasOrderItems)
        {
            TempData["ErrorMessage"] =
                "Bu ürüne bağlı yorum, sepet veya sipariş kayıtları " +
                "bulunduğu için ürün silinemez.";

            return RedirectToAction(nameof(Delete), new { id });
        }

        // Ürüne ait görselleri sil
        var images = context.ProductImages
            .Where(pi => pi.ProductId == id)
            .ToList();

        context.ProductImages.RemoveRange(images);

        // Ürünü sil
        context.Products.Remove(product);

        // Değişiklikleri veritabanına kaydet
        context.SaveChanges();

        TempData["SuccessMessage"] =
            "Ürün başarıyla silindi.";

        return RedirectToAction("Index", "Home");
    }

}
