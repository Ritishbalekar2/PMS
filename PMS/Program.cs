using MySqlConnector;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ Test MySQL Connection (Aiven)
try
{
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    using var conn = new MySqlConnection(connStr);
    conn.Open();
    Console.WriteLine("✅ Connected successfully to Aiven MySQL!");
}
catch (Exception ex)
{
    Console.WriteLine("❌ Connection failed: " + ex.Message);
}
// ✅ Test ends here

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); // ✅ Keep this ONCE
