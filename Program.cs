using JonaPark.Data;
using JonaPark.Models;
using JonaPark.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var esDesarrollo = builder.Environment.IsDevelopment();

// --- Base de datos (SQL Server). Reintenta solo ante fallos transitorios de red.
builder.Services.AddDbContext<JonaParkContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(maxRetryCount: 3)));

// --- MVC con protecci�n anti-CSRF en TODOS los POST (los formularios con asp-action ya incluyen el token)
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddAntiforgery(options =>
    options.Cookie.SecurePolicy = esDesarrollo ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always);

// --- Claves de protecci�n de datos persistentes (evita tokens inv�lidos tras reiniciar la app en el hosting)
if (!esDesarrollo)
{
    builder.Services.AddDataProtection()
        .SetApplicationName("JonaPark")
        .PersistKeysToFileSystem(new DirectoryInfo(
            Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys")));

    // Detr�s de IIS el puerto HTTPS no se detecta solo
    builder.Services.AddHttpsRedirection(options => options.HttpsPort = 443);
}

// --- L�mite de peticiones por IP en el formulario de reserva (evita spam de correos y bots)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("reservas", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0
            }));
});

// --- Servicio SMTP para el correo de confirmaci�n
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<EmailService>();

var app = builder.Build();

// --- Migraciones: si la BBDD no responde, queda registrado en el log en lugar de bloquear el arranque en silencio
using (var scope = app.Services.CreateScope())
{
    try
    {
        var ctx = scope.ServiceProvider.GetRequiredService<JonaParkContext>();
        app.Logger.LogInformation("Aplicando migraciones...");
        ctx.Database.Migrate();
        app.Logger.LogInformation("Base de datos lista.");
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex, "No se pudo conectar o migrar la base de datos.");
    }
}

// --- Middleware
if (!esDesarrollo)
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();

    // Cabeceras de seguridad. La CSP permite solo recursos propios y Google Fonts (lo �nico externo del proyecto).
    app.Use(async (context, next) =>
    {
        var h = context.Response.Headers;
        h["X-Content-Type-Options"] = "nosniff";
        h["X-Frame-Options"] = "DENY";
        h["Referrer-Policy"] = "strict-origin-when-cross-origin";
        h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        h["Content-Security-Policy"] =
            "default-src 'self'; " +
            "img-src 'self' data: https://i.ibb.co; " +
            "script-src 'self' 'unsafe-inline'; " +
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com; " +
            "base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
        await next();
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();