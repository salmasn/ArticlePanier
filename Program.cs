using Microsoft.EntityFrameworkCore;
using GestionArticles.Data;
using GestionArticles.Data.Repository;
using GestionArticles.ViewModels;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ? Configuration du DbContext (sans Factory pour éviter les conflits)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ? Enregistrement des Repositories avec leurs interfaces
builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>(); // ? AVEC INTERFACE

// ? Enregistrement des ViewModels
builder.Services.AddScoped<ArticleViewModel>();
builder.Services.AddScoped<PanierViewModel>();
builder.Services.AddScoped<OrderViewModel>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();