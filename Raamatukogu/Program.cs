using Microsoft.EntityFrameworkCore;
using Raamatukogu.Data;
using Raamatukogu.ApplicationServices.Services;
using Raamatukogu.Core.ServiceInterface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Andmebaasi ühenduse andmed loetakse sisse appsettings.json failist.
// UseSqlServer ütleb, et kasutatakse meie SQL Server Management Studio andmebaasi, mida koolis koguaeg kasutanud oleme.
builder.Services.AddDbContext<RaamatukoguContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBookServices, BookServices>();
builder.Services.AddScoped<IReaderServices, ReaderServices>();
builder.Services.AddScoped<ILoanServices, LoanServices>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();