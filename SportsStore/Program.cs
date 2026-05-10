using Microsoft.EntityFrameworkCore;
using SportsStore.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<StoreDbContext>(opts =>
{
   opts.UseSqlServer(builder.Configuration["ConnectionStrings:SportsStoreConnection"]);
});
builder.Services.AddDbContext<AppIdentityDbContext>(opts =>
{
   opts.UseSqlServer(builder.Configuration["ConnectionStrings:IdentityConnection"]);
});
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
   .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddScoped<IStoreRepository, EFStoreRepository>();
builder.Services.AddScoped<IOrderRepository, EFOrderRepository>();

builder.Services.AddScoped<Cart>(sp => SessionCart.GetCart(sp));
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

if (app.Environment.IsProduction())
{
   app.UseExceptionHandler("/error");
}

app.UseRequestLocalization(opts =>
{
   opts.AddSupportedCultures("en-US")
   .AddSupportedUICultures("en-US")
   .SetDefaultCulture("en-US");
});

// app.MapGet("/", () => "Hello World!");
app.UseStaticFiles();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("category-page",
   "{category}/Page{productPage:int}",
   new { Controller = "Home", action = "Index" });

app.MapControllerRoute("page",
   "Page{productPage:int}",
   new { Controller = "Home", action = "Index" });

app.MapControllerRoute("category",
   "{category}",
   new { Controller = "Home", action = "Index" });

app.MapControllerRoute("pagination",
   "Products/Page{productPage}",
   new { Controller = "Home", action = "Index" });

app.MapDefaultControllerRoute();
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/admin/{*catchall}", "/Admin/Index");

SeedData.EnsurePopulated(app);
IdentitySeedData.EnsurePopulated(app);

app.Run();


