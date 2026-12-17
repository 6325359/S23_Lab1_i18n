using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;
using ZombieParty.Models;

namespace ZombieParty.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        // S23 Labo 1 - PARTIE 1 : Service de localisation injecté pour HomeController
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(ILogger<HomeController> logger, IStringLocalizer<HomeController> localizer)
        {
            _logger = logger;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // S23 Labo 1 - PARTIE 1 : Enregistre la langue choisie dans un cookie pour 1 an
        // puis redirige l'utilisateur vers la page d'où il venait (returnUrl)
        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            // Construit la valeur du cookie au format attendu par ASP.NET Core Localization
            var cookie = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture));
            var name = CookieRequestCultureProvider.DefaultCookieName;

            // Ajoute le cookie dans la réponse HTTP avec une expiration d'un an
            Response.Cookies.Append(name, cookie, new CookieOptions
            {
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddYears(1),
            });

            // LocalRedirect protège contre les redirections vers des sites externes
            return LocalRedirect(returnUrl);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
