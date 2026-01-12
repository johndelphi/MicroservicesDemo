using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapGet("/", async (ProductDbContext db) =>
            {
                return await db.Products.ToListAsync();
            })
            .WithName("GetAllProducts");

        group.MapGet("/{id}", async (int id, ProductDbContext db) =>
            {
                var product = await db.Products.FindAsync(id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            })
            .WithName("GetProductById");

        group.MapPost("/", async (Product product, ProductDbContext db) =>
            {
                db.Products.Add(product);
                await db.SaveChangesAsync();
                return Results.Created($"/api/products/{product.Id}", product);
            })
            .WithName("CreateProduct");

        group.MapPut("/{id}", async (int id, Product product, ProductDbContext db) =>
            {
                if (id != product.Id)
                    return Results.BadRequest();

                db.Entry(product).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithName("UpdateProduct");

        group.MapDelete("/{id}", async (int id, ProductDbContext db) =>
            {
                var product = await db.Products.FindAsync(id);
                if (product is null)
                    return Results.NotFound();

                db.Products.Remove(product);
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
            .WithName("DeleteProduct");
    }
}