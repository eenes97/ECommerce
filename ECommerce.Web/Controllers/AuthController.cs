using Microsoft.EntityFrameworkCore;
using ECommerce.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using ECommerce.Web.Models.Auth;
using App.Data.Data;
using App.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace ECommerce.Web.Controllers
{

    public class AuthController( AppDbContext context, IPasswordHasher<UserEntity> passwordHasher, PasswordResetEmailService emailService) : Controller
    {
        // Kullanıcı Kaydı
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterRequest request)
        {
            // 1. Form doğrulaması
            if (!ModelState.IsValid)
                return View(request);

            // 2. E-posta adresini düzenle
            var email = request.Email.Trim();

            // 3. E-posta daha önce kullanılmış mı?
            if (context.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError(
                    nameof(request.Email),
                    "Bu e-posta adresi zaten kayıtlı."
                );

                return View(request);
            }

            // 4. Müşteri rolünü veritabanından bul
            var buyerRole = context.Roles
                .FirstOrDefault(r => r.Name == "buyer");

            if (buyerRole is null)
            {
                ModelState.AddModelError(
                    "",
                    "Müşteri rolü bulunamadı."
                );

                return View(request);
            }

            // 5. Yeni kullanıcı oluştur
            var user = new UserEntity
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                RoleId = buyerRole.Id,
                Enabled = true,
                CreatedAt = DateTime.UtcNow
            };

            // 6. Şifreyi hash'le
            user.Password = passwordHasher.HashPassword(
                user,
                request.Password
            );

            // 7. Kullanıcıyı veritabanına kaydet
            context.Users.Add(user);
            context.SaveChanges();

            // 8. Giriş sayfasına yönlendir
            return RedirectToAction("Login", "Auth");
        }


        // Kullanıcı Girişi
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            // 1. Form doğrulaması
            if (!ModelState.IsValid)
                return View(request);

            // 2. Kullanıcıyı veritabanında bul
            var email = request.Email.Trim();

            var user = context.Users
                .FirstOrDefault(u => u.Email == email && u.Enabled);

            // 3. Kullanıcı bulunamadıysa
            if (user is null)
            {
                ModelState.AddModelError(
                    "",
                    "E-posta veya şifre hatalı."
                );

                return View(request);
            }

            // 4. Şifreyi doğrula
            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "E-posta veya şifre hatalı."
                );

                return View(request);
            }

            // 5. Kullanıcının rolünü getir
            var role = context.Roles
                .FirstOrDefault(r => r.Id == user.RoleId);

            if (role is null)
            {
                ModelState.AddModelError(
                    "",
                    "Kullanıcı rolü bulunamadı."
                );

                return View(request);
            }

            // 6. Kullanıcı kimlik bilgilerini oluştur
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role.Name)
            };

                var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
                );

                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // 7. Authentication cookie oluştur
                await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                }
            );

            // 8. Ana sayfaya yönlendir
            return RedirectToAction("Index", "Home");
        }


        // Şifremi Unuttum
        public IActionResult ForgotPassword()
        {
            return View();
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            AuthForgotPasswordViewModel model)
        {
            // 1. Form doğrulaması
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 2. E-posta adresini düzenle
            var email = model.Email.Trim();

            // 3. Kullanıcıyı veritabanında ara
            var user = context.Users.FirstOrDefault(u =>
                u.Email == email && u.Enabled);

            if (user is not null)
            {
                var now = DateTime.UtcNow;

                // 4. Önceki aktif token'ları geçersiz kıl
                var oldTokens = context.PasswordResetTokens
                    .Where(t =>
                        t.UserId == user.Id &&
                        t.UsedAtUtc == null &&
                        t.ExpiresAtUtc > now)
                    .ToList();

                foreach (var oldToken in oldTokens)
                {
                    oldToken.ExpiresAtUtc = now;
                }

                // 5. Yeni token oluştur
                var token =
                    PasswordResetTokenService.GenerateToken();

                // 6. Token'ın hash değerini hesapla
                var tokenHash =
                    PasswordResetTokenService.HashToken(token);

                // 7. Token kaydını oluştur
                var passwordResetToken = new PasswordResetTokenEntity
                {
                    UserId = user.Id,
                    TokenHash = tokenHash,
                    CreatedAtUtc = now,
                    ExpiresAtUtc = now.AddMinutes(30),
                    UsedAtUtc = null
                };

                // 8. Veritabanına kaydet
                context.PasswordResetTokens.Add(passwordResetToken);
                context.SaveChanges();

                // 9. Şifre sıfırlama bağlantısını oluştur
                var resetLink = Url.Action(
                    action: "ResetPassword",
                    controller: "Auth",
                    values: new
                    {
                        email = user.Email,
                        token = token
                    },
                    protocol: Request.Scheme
                );

                if (string.IsNullOrWhiteSpace(resetLink))
                {
                    throw new InvalidOperationException(
                        "Şifre sıfırlama bağlantısı oluşturulamadı.");
                }

                // 10. Gmail SMTP üzerinden e-posta gönder
                await emailService.SendAsync(
                    user.Email,
                    resetLink
                );
            }

            // 11. Kayıtlı ve kayıtsız e-posta için aynı mesaj
            ViewBag.Info =
                "Eğer e-posta adresiniz sistemimizde kayıtlıysa " +
                "şifre sıfırlama bağlantısı gönderilmiştir.";

            return View(model);
        }



        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            // 1. E-posta ve token kontrolü
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return BadRequest("Şifre sıfırlama bağlantısı geçersiz.");
            }

            // 2. Kullanıcıyı bul
            var user = context.Users.FirstOrDefault(u =>
                u.Email == email.Trim() && u.Enabled);

            if (user is null)
            {
                return BadRequest("Şifre sıfırlama bağlantısı geçersiz.");
            }

            // 3. Token'ın hash değerini hesapla
            var tokenHash = PasswordResetTokenService.HashToken(token);

            // 4. Token'ın geçerli olup olmadığını kontrol et
            var now = DateTime.UtcNow;

            var isValidToken = context.PasswordResetTokens.Any(t =>
                t.UserId == user.Id &&
                t.TokenHash == tokenHash &&
                t.UsedAtUtc == null &&
                t.ExpiresAtUtc > now);

            if (!isValidToken)
            {
                return BadRequest(
                    "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");
            }

            // 5. ViewModel oluştur
            var model = new AuthResetPasswordViewModel
            {
                Email = user.Email,
                Token = token
            };

            // 6. Yeni şifre belirleme sayfasını göster
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(AuthResetPasswordViewModel model)
        {
            // 1. Form doğrulaması
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 2. Kullanıcıyı bul
            var email = model.Email.Trim();

            var user = context.Users.FirstOrDefault(u =>
                u.Email == email && u.Enabled);

            if (user is null)
            {
                ModelState.AddModelError(
                    "",
                    "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş."
                );

                return View(model);
            }

            // 3. Token'ın hash değerini hesapla
            var tokenHash =
                PasswordResetTokenService.HashToken(model.Token);

            var now = DateTime.UtcNow;

            // 4. Şifre güncelleme ve token kullanımını
            // aynı veritabanı transaction'ında gerçekleştireceğiz
            using var transaction = context.Database.BeginTransaction();

            // 5. Geçerli token'ı yalnızca bir kez kullanılacak
            // şekilde atomik olarak işaretle
            var updatedTokenCount = context.PasswordResetTokens
                .Where(t =>
                    t.UserId == user.Id &&
                    t.TokenHash == tokenHash &&
                    t.UsedAtUtc == null &&
                    t.ExpiresAtUtc > now)
                .ExecuteUpdate(setters => setters
                    .SetProperty(t => t.UsedAtUtc, (DateTime?)now));

            if (updatedTokenCount != 1)
            {
                transaction.Rollback();

                ModelState.AddModelError(
                    "",
                    "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş."
                );

                return View(model);
            }

            // 6. Yeni şifreyi güvenli şekilde hash'le
            user.Password = passwordHasher.HashPassword(
                user,
                model.NewPassword
            );

            // 7. Kullanıcının şifresini güncelle
            context.SaveChanges();

            // 8. Transaction'ı tamamla
            transaction.Commit();

            // 9. Başarı mesajı
            TempData["Success"] =
                "Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";

            // 10. Login sayfasına yönlendir
            return RedirectToAction("Login", "Auth");
        }





        // Kullanıcı Çıkışı

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                "Bu sayfaya erişim yetkiniz bulunmuyor."
            );
        }

    }
}
