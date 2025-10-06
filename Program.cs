var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); // <-- Use this instead of AddControllers()

// Swagger is optional for API testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // <-- Needed to serve CSS/JS in wwwroot

app.UseRouting();
app.UseAuthorization();

// Map default controller route for MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CustomerMasterJW}/{action=Customer}/{id?}");

app.Run();