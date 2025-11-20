using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using proyecto_caldas.Data;
using proyecto_caldas.implementation;
using proyecto_caldas.Services;
var builder = WebApplication.CreateBuilder(args);




var connectionString = builder.Configuration
.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<DBContext>(options =>
    options.UseNpgsql(connectionString)
);

builder.Services.AddScoped<IUsuarioservice, UsuarioService>();
builder.Services.AddScoped<IPaswordServicio, PasswordServicio>();
builder.Services.AddScoped<ILoginServicio, LoginServicio>();


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
