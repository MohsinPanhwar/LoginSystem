using LoginSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session & Auth
builder.Services.AddSession();
builder.Services.AddAuthorization();

// HttpClient for API
builder.Services.AddHttpClient("TaskFlowApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7117/"); // Correct API port
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});


// AuthService
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

// Seed DB (optional)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
