using System.Globalization;
using System.Threading.RateLimiting;
using ElModkhom.Web.Data;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

// Safety net: the public demo must use its own local demo database.
if (!connectionString.Contains("Database=el_modkhom_demo", StringComparison.OrdinalIgnoreCase)
    && !connectionString.Contains("Database = el_modkhom_demo", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException(
        "Refusing to start: this public demo is configured only for the separate el_modkhom_demo database.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseMySQL(connectionString));

// ---------------------------------------------------------------- identity & security
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;   // no e-mail sender yet (see README: security roadmap)
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".ElModkhom.Auth";
    options.Cookie.HttpOnly = true;                    // not readable from JavaScript
    options.Cookie.SameSite = SameSiteMode.Lax;        // not sent on cross-site POSTs
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest             // http://localhost works in development
        : CookieSecurePolicy.Always;                   // HTTPS only in production
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});
// Re-check the account (password change, role change, lockout) at least every 5 minutes.
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(5));

builder.Services.AddAntiforgery(o =>
{
    o.Cookie.Name = ".ElModkhom.Antiforgery";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());           // every POST needs the anti-forgery token
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddRazorPages();

// Brute-force protection: 10 POSTs/minute/IP on the account pages, 300 requests/minute/IP elsewhere.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
    {
        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var isAccountPost = HttpMethods.IsPost(ctx.Request.Method)
                            && (ctx.Request.Path.StartsWithSegments("/Identity/Account") || ctx.Request.Path.StartsWithSegments("/Track"));
        return isAccountPost
            ? RateLimitPartition.GetFixedWindowLimiter("account:" + ip, _ => new FixedWindowRateLimiterOptions
            { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 })
            : RateLimitPartition.GetFixedWindowLimiter("site:" + ip, _ => new FixedWindowRateLimiterOptions
            { PermitLimit = 300, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 });
    });
});

builder.Services.AddScoped<DemoDataSeeder>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<SearchService>();
builder.Services.AddScoped<SetService>();
builder.Services.AddScoped<FinderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Security headers on every response
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    if (!app.Environment.IsDevelopment())
        h["Content-Security-Policy"] = "default-src 'self'; img-src 'self' data:; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; font-src https://fonts.gstatic.com; script-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    await next();
});

app.UseStaticFiles();

// Numbers always use "38.00" (en-US); only the UI language (month names) follows the language cookie: en, fr or ar.
var localization = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = new List<CultureInfo> { new("en-US") },
    SupportedUICultures = new List<CultureInfo> { new("en-US"), new("fr-FR"), new("ar-TN") }
};
localization.RequestCultureProviders.Clear();
localization.AddInitialRequestCultureProvider(new CustomRequestCultureProvider(ctx =>
    Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult("en-US",
        LanguageHelper.Current(ctx.Request) switch { "fr" => "fr-FR", "ar" => "ar-TN", _ => "en-US" }))));
app.UseRequestLocalization(localization);

// Pages with personal or admin data are never stored by browsers or proxies.
app.Use(async (ctx, next) =>
{
    var p = ctx.Request.Path;
    if (p.StartsWithSegments("/Orders") || p.StartsWithSegments("/Admin") || p.StartsWithSegments("/Checkout")
        || p.StartsWithSegments("/Cart") || p.StartsWithSegments("/Identity") || p.StartsWithSegments("/Wishlist") || p.StartsWithSegments("/Track"))
        ctx.Response.Headers["Cache-Control"] = "no-store";
    await next();
});

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Health check for monitoring: http://localhost:5085/health  (200 = database reachable, 503 = down)
app.MapGet("/health", async (ApplicationDbContext db) =>
{
    try
    {
        var ok = await db.Database.CanConnectAsync();
        return Results.Json(new { status = ok ? "healthy" : "unhealthy", database = ok ? "up" : "down", utc = DateTime.UtcNow },
            statusCode: ok ? 200 : 503);
    }
    catch
    {
        return Results.Json(new { status = "unhealthy", database = "down", utc = DateTime.UtcNow }, statusCode: 503);
    }
});

// Migrations, demo data and the development admin account: Development only.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<DemoDataSeeder>().SeedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // Optional development administrator. No default account or password is shipped.
        var adminEmail = app.Configuration["Admin:Email"];
        var adminPassword = app.Configuration["Admin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var created = await userManager.CreateAsync(admin, adminPassword);
                if (!created.Succeeded)
                    logger.LogWarning("Could not create the configured development administrator: {Errors}",
                        string.Join("; ", created.Errors.Select(e => e.Description)));
            }
            if (await userManager.FindByEmailAsync(adminEmail) is { } existing
                && !await userManager.IsInRoleAsync(existing, "Admin"))
                await userManager.AddToRoleAsync(existing, "Admin");
        }
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex,
            "Startup database step failed. 'Access denied' = check the MySQL username and password you entered; 'connection refused' = MySQL is not running or the port is wrong; also check that el_modkhom_demo exists.");
        throw;
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();
