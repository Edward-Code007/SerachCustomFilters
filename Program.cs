using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using SearchEngine;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddScoped<FilterFeature>();
var app = builder.Build();

app.MapGet("filter", (
    [FromServices] FilterFeature filter,
    string? catname,
    string? brand,
    int? minPrice,
    int? maxPrice,
    int pagenumber = 1,
    int pagesize = 3) =>
{
    var filtrados = filter.Filter(new FilterFields(brand, minPrice, maxPrice, catname, pagenumber, pagesize));
    return filtrados;
}).AddEndpointFilter<MinMaxPriceFilter>();


app.Run();



