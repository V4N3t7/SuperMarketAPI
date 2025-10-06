using Microsoft.OpenApi.Models;
using SuperMarketAPI.DTOs;
using SuperMarketAPI.Services.Products;
using SuperMarketAPI.Services.Users;

namespace SuperMarketAPI.Endpoints
{
    public static class UserEndpoints
    {
        public static void Add(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/users").WithTags("users");

            group.MapGet("/", async (IUserServices userServices) =>
            {
                var users = await userServices.GetUsers();
                //200: OK

                return Results.Ok(users);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener Usuarios",
                Description = "Muestra una lista de todos los usuarios"
            });

            group.MapGet("/{id}", async (int id, IUserServices userServices) =>
            {
                var user = await userServices.GetUser(id);
                if (user == null)
                    return Results.NotFound(); //404 = ERROR 
                return Results.Ok(user); //200 = OK
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Obtener Usuario",
                Description = "Buscar usuario por id"
            });

            group.MapPost("/", async (UserRequest user, IUserServices userServices) =>
            {
                if (user == null)
                    return Results.BadRequest();

                var id = await userServices.PostUser(user);
                return Results.Created($"api/users/{id}", user);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Crear Usuario",
                Description = "Crear un nuevo usuario"
            });

            group.MapPut("/{id}", async (int id, UserRequest user, IUserServices userServices) =>
            {


                var result = await userServices.PutUser(id, user);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.Ok(result);
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Modificar Usuario",
                Description = "Actualiza un usuario existente"
            });

            group.MapDelete("/{id}", async (int id, IUserServices userServices) =>
            {


                var result = await userServices.DeleteUser(id);
                if (result == -1)
                    return Results.NotFound();
                else
                    return Results.NoContent(); //204 el recurso no existe
            }).WithOpenApi(o => new OpenApiOperation(o)
            {
                Summary = "Eliminar Usuario",
                Description = "Elimina un usuario existente"
            });

        }   
    }
}
