using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MultiHospitalAppointmentSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Configure services
builder.Services.AddControllersWithViews();

// ✅ Register ApplicationDbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Enable Session and HTTP Context Accessor
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ✅ Optional: Seed initial data if needed
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Seed(dbContext);  // Ensure you have a DbInitializer class or remove this line
}

// 🧱 Configure Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();         // ✅ Enable Session
app.UseAuthorization();

// 🌐 Define default route to Account/Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Patient}/{action=index}/{id?}");

app.Run();
