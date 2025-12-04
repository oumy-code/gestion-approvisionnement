using Services;

var builder = WebApplication.CreateBuilder(args);

// Configurer DbContext pour EF Core
builder.Services.AddDbContext<Data.ApplicationDbContext>();

// Ajouter le service d'approvisionnement
builder.Services.AddScoped<IApprovisionnementService, ApprovisionnementService>();

// Ajouter MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configurer le pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Route par défaut
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Approvisionnement}/{action=Lister}");

app.Run();
