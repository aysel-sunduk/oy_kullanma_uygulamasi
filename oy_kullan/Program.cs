using oy_kullan.Data;
using oy_kullan.SOAP;
using CoreWCF;
using CoreWCF.Configuration;
using oy_kullan.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using oy_kullan;
using SoapCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5); // Set timeout for the session
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Buraya HttpClient yapýlandýrmasýný ekliyoruz
builder.Services.AddHttpClient();

builder.Services.AddScoped<IUserRepository, UserRepository>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Identity Servislerini ekliyoruz
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
})
.AddEntityFrameworkStores<AppDbContext>() // DbContext'i tanýmladýk
.AddDefaultTokenProviders(); // Token saðlayýcýlarý ekledik



builder.Services.AddScoped<IPasswordService, PasswordService>();

// SOAP Servisini kaydet
builder.Services.AddScoped<IResetPasswordService, ResetPasswordService>();  // ResetPasswordService'i Scoped olarak ekleyin

// EmailService'i DI container'a ekleyin.
builder.Services.AddTransient<SmtpEmailService>();


// PostgreSQL baðlantý dizesi ile DbContext'i yapýlandýrma
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// CoreWCF servislerini ekleyelim
builder.Services.AddServiceModelServices();

var app = builder.Build();



// SOAP servisini ve endpoint'i kaydet
app.UseServiceModel(builder =>
{
    builder.AddService<ResetPasswordService>();
    builder.AddServiceEndpoint<ResetPasswordService, IResetPasswordService>(new BasicHttpBinding(), "/ResetPasswordService.svc");
});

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
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "kayit",
    pattern: "kayit.html",
    defaults: new { controller = "Kayit", action = "Index" });

app.MapControllerRoute(
    name: "giris",
    pattern: "giris.html",
    defaults: new { controller = "Giris", action = "Index" });

app.Run();
