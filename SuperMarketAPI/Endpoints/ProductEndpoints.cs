using Microsoft.OpenApi.Models;
using SuperMarketAPI.DTOs;
using SuperMarketAPI.Services.Products;

namespace SuperMarketAPI.Endpoints
{
    public static class ProductEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/products").WithTags("Products");

            group.MapGet("/", async (IProductServices productServices) =>
            {
                var products = await productServices.GetProducts();
                //200: OK

                return Results.Ok(products);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener Productos",
                Description = "Muestra una lista de todos los productos"
            });

            group.MapGet("/{id}", async (int id, IProductServices productServices) =>
            {
                var product = await productServices.GetProduct(id);
                if (product == null)
                    return Results.NotFound(); //404 = ERROR 
                return Results.Ok(product); //200 = OK
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener Producto",
                Description = "Buscar producto por id"
            });

            group.MapPost("/", async (ProductRequest product, IProductServices productServices) =>
            {
                if (product == null)
                    return Results.BadRequest();

                var id = await productServices.PostProduct(product);
                return Results.Created($"api/products/{id}", product);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear Producto",
                Description = "Crear un nuevo producto"
            });

            group.MapPut("/{id}", async (int id, ProductRequest product, IProductServices productServices) =>
            {


                var result = await productServices.PutProduct(id, product);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(product);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar Producto",
                Description = "Actualiza un producto existente"
            });

            group.MapDelete("/{id}", async (int id, IProductServices productServices) =>
            {


                var result = await productServices.DeleteProduct(id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 el recurso no existe
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar Producto",
                Description = "Elimina un producto existente"
            });
        }
    }
}
