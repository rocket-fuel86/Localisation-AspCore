using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace HW7.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            // встановлюємо cookie з культурою, запам'ятовуємо обрану в списку мову на 1 рік
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl);
        }
    }
}