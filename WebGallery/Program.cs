using App.Domain;
using App.Domain.Entities.AdminAgg;
using App.Infra.DataBase;
using App.Infra.EfCore;
using App.Services;
using Serilog;
using WebGallery.Middleware;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Home/Index", "");
    options.Conventions.AuthorizeAreaFolder("Admin", "/");
}).AddRazorRuntimeCompilation();

//Serilog Configs
builder.Logging.ClearProviders();
Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Warning()
            .WriteTo.File(
                Path.Combine(Directory.GetCurrentDirectory(), "logs", "EGallery.txt"),
                rollingInterval: RollingInterval.Infinite)
            .CreateLogger();

builder.Host.UseSerilog();

//Cookie Base Auth
builder.Services.AddAuthentication("AdminCookie")
    .AddCookie("AdminCookie", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

//Map Admin to AdminUserOption.cs
builder.Services.Configure<AdminUserOption>(builder.Configuration.GetSection("Admin"));

//Register AppSettings to SiteSettings.cs
var siteSettings = builder.Configuration.GetSection(nameof(SiteSettings)).Get<SiteSettings>();
builder.Services.AddSingleton(siteSettings);

#region RegisterServices
builder.Services.AddInfrastructure(siteSettings);
builder.Services.AddAppServices();
builder.Services.AddRepository();
#endregion

var app = builder.Build();

app.UseExceptionMiddleware();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseStatusCodePagesWithRedirects("/Home/NotFound");

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
