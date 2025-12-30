var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Keep this

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map MVC controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Visitor}/{action=Index}/{id?}");

// Map Razor Pages
app.MapRazorPages(); // <-- ADD THIS

// Redirect root '/' to Razor Page Visitor/Index
// Redirect root '/' to Razor Page Visitor/Index
app.MapGet("/", context =>
{
    context.Response.Redirect("/Visitor/Index");
    return Task.CompletedTask;
});

app.Run();
