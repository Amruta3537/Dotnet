
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

var app = builder.Build();


// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();



// Why MVC used in companies:
// Proper project structure
// Easy maintenance
// Separation of concerns
// Scalable applications
// Team collaboration

//What is MVC folder structure:
// Models → Data classes
// Views → UI pages
// Controllers → Business logic / control logic
// wwwroot → CSS, JS files


//What is routing in MVC:

// Routing maps URL to controller/action.