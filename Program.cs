using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Flight.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews(options =>
{
    
    options.Conventions.Add(new RouteTokenTransformerConvention(new SlugifyParameterTransformer()));
});

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});


builder.Services.AddDbContext<FlightContext>(options =>
    options.UseSqlite("Data Source=Flight.sqlite"));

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
    pattern: "{controller=Flight}/{action=Index}/{id?}/{slug?}");
app.Run();


public class SlugifyParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
    {
        if (value == null) return null;

        // Converts PascalCase or spaces into lowercase hyphenated slug
        var str = value.ToString()!;
        str = System.Text.RegularExpressions.Regex.Replace(str, "([a-z])([A-Z])", "$1-$2");
        str = str.Replace(" ", "-").ToLower();
        return str;
    }
}