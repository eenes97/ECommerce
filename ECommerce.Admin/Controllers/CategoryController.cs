using Microsoft.AspNetCore.Authorization;
using App.Data.Entities;
using ECommerce.Admin.ViewModels;
using App.Data.Data;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Admin.Controllers;

[Authorize(Roles = "admin")]
public class CategoryController(AppDbContext context) : Controller
{
    // Kategori Oluşturma
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CategoryCreateViewModel model)
    {
        // Validasyon kontrolü
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Aynı isimde kategori var mı?
        if (context.Set<CategoryEntity>()
            .Any(c => c.Name == model.Name))
        {
            ModelState.AddModelError(
                nameof(model.Name),
                "Bu isimde bir kategori zaten mevcut.");

            return View(model);
        }

        // ViewModel -> Entity dönüşümü
        var category = new CategoryEntity
        {
            Name = model.Name,
            Color = model.Color,
            IconCssClass = model.IconCssClass,
            CreatedAt = DateTime.Now
        };

        // Entity'yi veritabanına ekle
        context.Set<CategoryEntity>().Add(category);

        // Değişiklikleri kaydet
        context.SaveChanges();

        // Başarı mesajı
        ViewBag.SuccessMessage = "Kategori başarıyla oluşturuldu.";

        return View(new CategoryCreateViewModel());
    }



    // Kategori Düzenleme

    [HttpGet]
    [Route("category/{id}/edit")]
    public IActionResult Edit(int id)
    {
        // Düzenlenecek kategoriyi veritabanında bul
        var category = context.Set<CategoryEntity>()
            .FirstOrDefault(c => c.Id == id);

        // Kategori bulunamadıysa 404 döndür
        if (category is null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        // Entity -> ViewModel dönüşümü
        var model = new CategoryEditViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            IconCssClass = category.IconCssClass
        };

        // View'a ViewModel gönder
        return View(model);
    }


    [HttpPost]
    [Route("category/{id}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, CategoryEditViewModel model)
    {
        // URL'deki ID ile formdaki ID aynı mı?
        if (id != model.Id)
        {
            return BadRequest("Geçersiz kategori ID.");
        }

        // Validasyon kontrolü
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Güncellenecek kategoriyi bul
        var category = context.Set<CategoryEntity>()
            .FirstOrDefault(c => c.Id == id);

        if (category is null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        // Aynı isimde başka kategori var mı?
        bool categoryExists = context.Set<CategoryEntity>()
            .Any(c => c.Name == model.Name && c.Id != id);

        if (categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.Name),
                "Bu isimde başka bir kategori zaten mevcut.");

            return View(model);
        }

        // ViewModel -> Entity güncellemesi
        category.Name = model.Name;
        category.Color = model.Color;
        category.IconCssClass = model.IconCssClass;

        // Değişiklikleri veritabanına kaydet
        context.SaveChanges();

        ViewBag.SuccessMessage = "Kategori başarıyla güncellendi.";

        return View(model);
    }



    // Kategori Silme

    [HttpGet]
    [Route("category/{id}/delete")]
    public IActionResult Delete(int id)
    {
        // Silinecek kategoriyi veritabanından bul
        var category = context.Set<CategoryEntity>()
            .FirstOrDefault(c => c.Id == id);

        // Kategori bulunamazsa 404 döndür
        if (category is null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        // Entity -> ViewModel dönüşümü
        var model = new CategoryDeleteViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            IconCssClass = category.IconCssClass
        };

        // Silme onay sayfasına bilgileri gönder
        return View(model);
    }


    [HttpPost]
    [ActionName("Delete")]
    [Route("category/{id}/delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteCategory(int id)
    {
        // Silinecek kategoriyi bul
        var category = context.Set<CategoryEntity>()
            .FirstOrDefault(c => c.Id == id);

        if (category is null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        // Kategoriye bağlı ürün var mı?
        bool hasProducts = context.Set<ProductEntity>()
            .Any(p => p.CategoryId == id);

        if (hasProducts)
        {
            TempData["ErrorMessage"] =
                "Bu kategoriye bağlı ürünler bulunduğu için silinemez.";

            return RedirectToAction(nameof(Delete), new { id });
        }

        // Kategoriyi sil
        context.Set<CategoryEntity>().Remove(category);

        // Veritabanına kaydet
        context.SaveChanges();

        TempData["SuccessMessage"] =
            "Kategori başarıyla silindi.";

        return RedirectToAction("Index", "Home");
    }


}
