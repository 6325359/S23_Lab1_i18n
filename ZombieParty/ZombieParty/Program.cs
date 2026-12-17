using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ZombieParty.Models;
using ZombieParty.Models.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// S23 Labo 1 - PARTIE 1 : Configuration de l'internationalisation (i18n)
// =====================================================================
#region Localizer configuration
// Liste des cultures (langues et formats régionaux) supportées par l'application
CultureInfo[] supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("fr-CA")
};

// Indique que les fichiers de ressources (.resx) se trouvent dans le dossier "Resources"
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Ajoute le support des vues localisées (suffixe .en / .fr) et des DataAnnotations traduites
builder.Services.AddControllersWithViews()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization();

// Définit la langue par défaut (en-US) et les cultures autorisées
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culture: "en-US", uiCulture: "en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});
#endregion

// Add services to the container.
builder.Services.AddDbContext<ZombiePartyDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).UseLazyLoadingProxies());

var app = builder.Build();

// Active le middleware de localisation pour que chaque requête utilise la langue choisie (cookie)
var locOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (locOptions != null)
{
    app.UseRequestLocalization(locOptions.Value);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
