using ProductService.Models;
using ProductService.Repositories;

namespace ProductService.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", async (IProductRepository repo) =>
            {
                var products = await repo.GetAllAsync();
                return Results.Ok(products);
            })
            .WithName("GetAllProducts");

        group.MapGet("/{id}", async (int id, IProductRepository repo) =>
            {
                var product = await repo.GetByIdAsync(id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            })
            .WithName("GetProductById");

        group.MapPost("/", async (Product product, IProductRepository repo) =>
            {
                var created = await repo.CreateAsync(product);
                return Results.Created($"/api/products/{created.Id}", created);
            })
            .WithName("CreateProduct");

        group.MapPut("/{id}", async (int id, Product product, IProductRepository repo) =>
            {
                var success = await repo.UpdateAsync(id, product);
                return success ? Results.NoContent() : Results.BadRequest();
            })
            .WithName("UpdateProduct");

        group.MapDelete("/{id}", async (int id, IProductRepository repo) =>
            {
                var success = await repo.DeleteAsync(id);
                return success ? Results.NoContent() : Results.NotFound();
            })
            .WithName("DeleteProduct");
    }
}