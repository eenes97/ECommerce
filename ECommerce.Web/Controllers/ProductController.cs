using Microsoft.EntityFrameworkCore;
using App.Data.Entities;
using ECommerce.Web.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using App.Data.Data;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

public class ProductController(AppDbContext context) : Controller
{
    // Ürün Oluşturma


    [HttpGet]
    [Authorize(Roles = "seller")]
    public IActionResult Create()
    {
        var categories = context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToList();

        ViewBag.Categories = categories;

        return View();
    }



    [HttpPost]
    [Authorize(Roles = "seller")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProductCreateViewModel model)
    {
        if (!context.Categories.Any(c => c.Id == model.CategoryId))
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Seçilen kategori bulunamadı.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View(model);
        }

        var sellerId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var product = new ProductEntity
        {
            SellerId = sellerId,
            CategoryId = model.CategoryId,
            Name = model.Name,
            Price = model.Price,
            Details = model.Details,
            StockAmount = (byte)model.StockAmount,
            CreatedAt = DateTime.UtcNow,
            Enabled = true
        };

        context.Products.Add(product);
        context.SaveChanges();

        TempData["SuccessMessage"] = "Ürün başarıyla oluşturuldu.";

        return RedirectToAction("Create");
    }


        [HttpGet]
        [Authorize(Roles = "seller")]
        public IActionResult Edit(int id)
        {
            var sellerIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(sellerIdValue, out int sellerId))
                return Unauthorized();



        var product = context.Products
            .FirstOrDefault(p => p.Id == id
                              && p.SellerId == sellerId
                              && p.Enabled);



        if (product is null)
                return NotFound();

            var model = new ProductEditViewModel
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Price = product.Price,
                Details = product.Details,
                StockAmount = product.StockAmount
            };

            ViewBag.Categories = context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View(model);
        }


    [HttpPost]
    [Authorize(Roles = "seller")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProductEditViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var sellerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(sellerIdValue, out int sellerId))
            return Unauthorized();

        var product = context.Products
            .FirstOrDefault(p => p.Id == id
                              && p.SellerId == sellerId
                              && p.Enabled);

        if (product is null)
            return NotFound();

        if (!context.Categories.Any(c => c.Id == model.CategoryId))
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Seçilen kategori bulunamadı.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View(model);
        }

        product.CategoryId = model.CategoryId;
        product.Name = model.Name;
        product.Price = model.Price;
        product.Details = model.Details;
        product.StockAmount = (byte)model.StockAmount;

        context.SaveChanges();

        TempData["SuccessMessage"] =
            "Ürün başarıyla güncellendi.";

        return RedirectToAction(nameof(Edit), new { id = product.Id });
    }




    [HttpGet]
    [Authorize(Roles = "seller")]
    public IActionResult Delete(int id)
    {
        var sellerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(sellerIdValue, out int sellerId))
            return Unauthorized();

        var product = context.Products
            .Where(p => p.Id == id
                     && p.SellerId == sellerId
                     && p.Enabled)
            .Select(p => new ProductDeleteViewModel
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                Price = p.Price,
                Details = p.Details,
                StockAmount = p.StockAmount
            })
            .FirstOrDefault();

        if (product is null)
            return NotFound();

        return View(product);
    }


    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Roles = "seller")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var sellerIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(sellerIdValue, out int sellerId))
            return Unauthorized();

        var product = context.Products
            .FirstOrDefault(p => p.Id == id
                              && p.SellerId == sellerId
                              && p.Enabled);

        if (product is null)
            return NotFound();

        // Soft Delete
        product.Enabled = false;

        context.SaveChanges();

        TempData["SuccessMessage"] = "Ürün başarıyla silindi.";

        return RedirectToAction("Index", "Home");
    }


    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Comment([Bind(Prefix = "NewComment")] ProductCommentViewModel model)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Unauthorized();

        var product = context.Products
        .Include(p => p.Category)
        .FirstOrDefault(p => p.Id == model.ProductId
                          && p.Enabled);

        if (product is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] =
                "Yorum bilgileri geçersiz. Lütfen tekrar deneyiniz.";

            return RedirectToAction(
                "ProductDetail",
                "Home",
                new
                {
                    categoryName = product.Category.Name,
                    title = product.Name,
                    id = product.Id
                });
        }

        var comment = new ProductCommentEntity
        {
            ProductId = product.Id,
            UserId = userId,
            Text = model.Text,
            StarCount = (byte)model.StarCount,
            IsConfirmed = false,
            CreatedAt = DateTime.UtcNow
        };

        context.ProductComments.Add(comment);
        context.SaveChanges();

        TempData["SuccessMessage"] =
            "Yorumunuz kaydedildi. Yönetici onayından sonra yayınlanacaktır.";

        return RedirectToAction(
            "ProductDetail",
            "Home",
            new
            {
                categoryName = product.Category.Name,
                title = product.Name,
                id = product.Id
            });
    }

}
