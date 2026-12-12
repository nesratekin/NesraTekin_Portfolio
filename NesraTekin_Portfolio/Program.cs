using BusinessLayer;
using DataAccessLayer;
using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using NesraTekin_Portfolio.Infrastructure;
using NesraTekin_Portfolio.Infrastructure.Email;
using Serilog;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Sunucu yazılımı bilgisini (Server: Kestrel) yanıtlarda gösterme.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// ---------- Loglama (Serilog: konsol + günlük dönen dosya, ayarlar appsettings.json → "Serilog") ----------
builder.Host.UseSerilog((context, services, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// ---------- Katmanlar ----------
builder.Services.AddDataAccessLayer(builder.Configuration.GetConnectionString("DefaultConnection"));
builder.Services.AddBusinessLayer();

// ---------- Kimlik doğrulama (ASP.NET Core Identity) ----------
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredUniqueChars = 4;

        // Brute force koruması: 5 hatalı denemede hesap 15 dakika kilitlenir.
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<Context>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".NT.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.LoginPath = "/Admin/Account/Login";
    options.LogoutPath = "/Admin/Account/Logout";
    options.AccessDeniedPath = "/Admin/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = ".NT.Antiforgery";
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

// ---------- MVC: tüm POST isteklerinde CSRF doğrulaması zorunlu ----------
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Admin formlarındaki tür dönüşümü hataları Türkçe gösterilir.
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Bu alan zorunludur.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"'{value}' değeri '{field}' alanı için geçerli değil.");
    messages.SetValueIsInvalidAccessor(value => $"'{value}' değeri geçerli değil.");
    messages.SetValueMustBeANumberAccessor(field => $"'{field}' alanı bir sayı olmalıdır.");
    messages.SetMissingBindRequiredValueAccessor(field => $"'{field}' alanı zorunludur.");
    messages.SetUnknownValueIsInvalidAccessor(field => $"'{field}' alanına girilen değer geçerli değil.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"'{value}' değeri geçerli değil.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alan bir sayı olmalıdır.");
});

// ---------- Data Protection anahtarları ----------
// Paylaşımlı hostingde (IIS, kullanıcı profili yok) anahtarlar varsayılan olarak yalnızca bellekte tutulur; her
// yeniden başlatmada admin oturumları ve form doğrulama belirteçleri geçersiz olur. Anahtarlar web'den sunulmayan
// App_Data/keys klasöründe saklanır; Windows'ta makine düzeyinde DPAPI ile şifrelenir.
var keysPath = Path.GetFullPath(builder.Configuration["DataProtection:KeysPath"] ?? "App_Data/keys", builder.Environment.ContentRootPath);
var dataProtection = builder.Services.AddDataProtection()
    .SetApplicationName("NesraTekin_Portfolio")
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath));
if (OperatingSystem.IsWindows())
{
    dataProtection.ProtectKeysWithDpapi(protectToLocalMachine: true);
}

// ---------- Uygulama servisleri ----------
builder.Services.AddMemoryCache();
builder.Services.Configure<FileStorageOptions>(builder.Configuration.GetSection(FileStorageOptions.SectionName));
builder.Services.AddSingleton<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<ISiteContextProvider, SiteContextProvider>();

builder.Services.AddHealthChecks().AddDbContextCheck<Context>("database");

// Türkçe karakterler (ş, ğ, ı, ü...) HTML çıktısında &#x...; yerine olduğu gibi yazılsın.
// <, >, &, " ve ' karakterleri yine encode edilir; XSS koruması değişmez.
// ---------- E-posta bildirimi (yeni iletişim mesajları) ----------
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddSingleton<ContactNotificationService>();
builder.Services.AddSingleton<IContactNotificationQueue>(sp => sp.GetRequiredService<ContactNotificationService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<ContactNotificationService>());

builder.Services.AddWebEncoders(options =>
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

// ---------- Rate limiting (IP başına) ----------
// Varsayılanlar: iletişim formu 10 dakikada 5, giriş sayfası 5 dakikada 10 istek.
// appsettings → RateLimiting bölümünden değiştirilebilir.
var contactPermitLimit = builder.Configuration.GetValue("RateLimiting:ContactPermitLimit", 5);
var loginPermitLimit = builder.Configuration.GetValue("RateLimiting:LoginPermitLimit", 10);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("contact", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = contactPermitLimit, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));

    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = loginPermitLimit, Window = TimeSpan.FromMinutes(5), QueueLimit = 0 }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", token);
    };
});

// ---------- Reverse proxy (Linux + Nginx gibi) arkasında gerçek IP / şema ----------
if (builder.Configuration.GetValue("ReverseProxy:Enabled", false))
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    });
}

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});

var app = builder.Build();

// ---------- HTTP pipeline ----------
if (app.Configuration.GetValue("ReverseProxy:Enabled", false))
{
    app.UseForwardedHeaders();
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error/500");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error/{0}");
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();

// Statik dosyalar 7 gün tarayıcı önbelleğinde tutulur (asp-append-version ile sürümlenir).
static void CacheStaticFiles(Microsoft.AspNetCore.StaticFiles.StaticFileResponseContext ctx) =>
    ctx.Context.Response.Headers.CacheControl = "public,max-age=604800";

app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = CacheStaticFiles });

var storage = app.Services.GetRequiredService<IFileStorageService>();
var storageOptions = app.Services.GetRequiredService<IOptions<FileStorageOptions>>().Value;
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storage.RootPath),
    RequestPath = storageOptions.RequestPath,
    OnPrepareResponse = CacheStaticFiles
});

app.UseSerilogRequestLogging();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}");

await app.InitializeDatabaseAsync();
await app.ImportPendingContentAsync();

app.Run();

/// <summary>Entegrasyon testleri (WebApplicationFactory) için erişilebilir.</summary>
public partial class Program
{
}
