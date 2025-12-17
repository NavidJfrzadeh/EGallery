using App.Domain;
using App.Infra.DataBase;
using App.Services;
using App.Infra.EfCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Home/Index", "{*catchall}");
});

//Register AppSettings to SiteSettings
var configurations = new ConfigurationBuilder()
    .AddJsonFile("appsettings.Development.json")
    .Build();
var siteSettings = configurations.GetSection(nameof(SiteSettings)).Get<SiteSettings>();
builder.Services.AddSingleton(siteSettings);

#region RegisterServices
builder.Services.AddRazorPages()
    .AddRazorRuntimeCompilation();
builder.Services.AddInfrastructure(siteSettings);
builder.Services.AddAppServices();
builder.Services.AddRepository();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
