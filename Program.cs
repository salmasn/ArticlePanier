using Microsoft.EntityFrameworkCore;
using GestionArticles.Data;
using GestionArticles.Data.Repository;
using GestionArticles.ViewModels;
using GestionArticles.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ✅ AJOUTER les contrôleurs pour l'API
builder.Services.AddControllers();

// ✅ AJOUTER Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Gestion Articles API",
        Version = "v1",
        Description = "API pour la gestion des articles, commandes et panier"
    });
});

// ✅ HttpClient pour l'API Panier
builder.Services.AddHttpClient<PanierApiService>(client =>
{
    client.BaseAddress = new Uri("https://thorough-contentment-production.up.railway.app");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Configuration du DbContext (pour Articles et Orders locaux)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Enregistrement des Repositories
builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Enregistrement des ViewModels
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

// ✅ Activer Swagger (disponible en dev et prod)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestion Articles API v1");
    options.RoutePrefix = "swagger"; // Accessible via /swagger
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ✅ Mapper les contrôleurs API
app.MapControllers();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();