using GLMSInfrastructure.Data;
using GLMSInfrastructure.Services;
using GLMSInfrastructure.Services;
using GLMSWeb.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<ContractsApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7163/");
});

builder.Services.AddHttpClient<CurrencyService>();
var app = builder.Build();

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

app.Run();
