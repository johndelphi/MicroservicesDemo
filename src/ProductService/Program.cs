using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;
using ProductService.Endpoints;


var builder = WebApplication.CreateBuilder(args);

//add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Add DbContext
builder.Services.AddScoped<ProductDbContext>(serviceProvider =>
{
    var optionsBuilder = new DbContextOptionsBuilder<ProductDbContext>();
    optionsBuilder.UseSqlServer(connectionString);
    return new ProductDbContext(optionsBuilder.Options);
});


var app = builder.Build();



// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// map endpoints
app.MapProductEndpoints();
app.Run();

