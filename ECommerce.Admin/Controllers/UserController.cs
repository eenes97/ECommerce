using App.Data.Data;
using ECommerce.Admin.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Admin.Controllers;

[Authorize(Roles = "admin")]
public class UserController(AppDbContext context) : Controller
{

    // Kullanıcı Listeleme
    [HttpGet]
    [Authorize(Roles = "admin")]
    public IActionResult List()
    {
        // 1. Kullanıcıları veritabanından getir
        var users = context.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                Email = u.Email,
                RoleName = u.Role.Name,
                Enabled = u.Enabled
            })
            .ToList();

        // 2. Liste ViewModel'ini oluştur
        var model = new UserListViewModel
        {
            Users = users
        };

        // 3. ViewModel'i sayfaya gönder
        return View(model);
    }



    // Satıcı Onaylama
    [HttpPost]
    [Authorize(Roles = "admin")]
    [ValidateAntiForgeryToken]
    public IActionResult Approve(int id)
    {
        // 1. Kullanıcıyı rol bilgisiyle birlikte getir
        var user = context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Id == id);

        // 2. Kullanıcı bulunamadıysa
        if (user is null)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        // 3. Yalnızca satıcılar onaylanabilir
        if (user.Role.Name != "seller")
        {
            TempData["UserError"] =
                "Yalnızca satıcı rolündeki kullanıcılar onaylanabilir.";

            return RedirectToAction(nameof(List));
        }

        // 4. Kullanıcı zaten aktifse
        if (user.Enabled)
        {
            TempData["UserError"] =
                "Bu satıcı zaten onaylanmış.";

            return RedirectToAction(nameof(List));
        }

        // 5. Satıcı hesabını aktif hale getir
        user.Enabled = true;

        // 6. Veritabanına kaydet
        context.SaveChanges();

        // 7. Başarı mesajı
        TempData["UserSuccess"] =
            "Satıcı başarıyla onaylandı.";

        return RedirectToAction(nameof(List));
    }

}
