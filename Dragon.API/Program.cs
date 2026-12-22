using Dragon.API.Helper;
using Dragon.API.Model;
using Dragon.Core.Services;
using Dragon.Database.Model;
using Dragon.Database.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public partial class Program
{
    private static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // AUTHENTICATION (JWT) 
        string secret = "abcdefghiJKLMNOPQRstuvwxyz1234567890";
        SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        TokenValidationParameters tokenParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey
        };

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = tokenParameters;
            })
            .Services.AddAuthorization();

        builder.Services.AddAuthorization();

        WebApplication app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();

        // SETUP
        string connectionString = builder.Configuration.GetConnectionString("CannonsDb") ?? throw new Exception("missing connection string");
        TicketRepository dbTicket = new TicketRepository(connectionString);
        UserRepository dbUser = new UserRepository(connectionString);
        AuthService authService = new AuthService(dbUser, signingKey);
        TicketService ticketService = new TicketService(dbTicket);

        // API 
        app.MapGet(ApiRoutes.Health.Ping, () => Results.Ok("pong"));
        app.MapGet(ApiRoutes.Health.PingSecured, () => Results.Ok("pong secured!")).RequireAuthorization();

        #region AUTHENTICATION        
        app.MapPost(ApiRoutes.User.Authentication.Register, async (LoginRequest login) =>
        {
            AuthResult newUser = await authService.RegisterUserAsync(login.Email, login.Password);
            if (!newUser.IsValid || newUser.CurrentUser == null)
            {
                return Results.BadRequest(newUser.Message);
            }

            UserResponse response = new UserResponse(newUser.CurrentUser);
            return Results.Created($"/api/user/{response.Id}", response);
        });

        app.MapPost(ApiRoutes.User.Authentication.Login, async (LoginRequest login) =>
        {
            AuthResult userAuth = await authService.IsValidUserAsync(login.Email, login.Password);
            if (!userAuth.IsValid || userAuth.CurrentUser == null)
            {
                return Results.Unauthorized();
            }

            string tokenString = authService.CreateJwtToken(userAuth.CurrentUser);

            return Results.Ok(new LoginResponse() { Token =  tokenString });
        });

        app.MapDelete($"{ApiRoutes.User.Authentication.Delete}/{{id}}", async (int id) =>
        {
            AuthResult deleteUser = await authService.DeleteUserAsync(id);

            if (!deleteUser.IsValid)
            {
                return Results.NotFound(new ApiError()
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = deleteUser.Message
                });
            }

            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole("Admin"));
        #endregion

        #region TICKETS
        app.MapGet(ApiRoutes.Ticket.Get.All, async () =>
        {
            IEnumerable<Ticket> tickets = await ticketService.GetAllTicketsAsync();
            return Results.Ok(tickets);
        }).RequireAuthorization();

        app.MapGet($"{ApiRoutes.Ticket.Get.ById}/{{id}}", async (int id) =>
        {
            Ticket? ticket = await ticketService.GetTicketByIdAsync(id);

            if (ticket == null)
            {
                return Results.NotFound(new ApiError
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Ticket ({id}) not found.",
                });
            }

            return Results.Ok(ticket);
        }).RequireAuthorization();

        app.MapGet($"{ApiRoutes.Ticket.Get.ByName}/{{name}}", async (string name) =>
        {
            Ticket? ticket = await ticketService.GetTicketByNameAsync(name);

            if (ticket == null)
            {
                return Results.NotFound(new ApiError
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Ticket ({name}) not found.",
                });
            }

            return Results.Ok(ticket);
        }).RequireAuthorization();

        app.MapPost(ApiRoutes.Ticket.Create, async (TicketRequest request) =>
        {
            Ticket ticket = new Ticket()
            {
                Name = request.Name,
                Type = request.Type,
                Expiry = request.Expiry
            };

            int ticketId = await ticketService.CreateTicketAsync(ticket);

            return Results.Ok($"Ticket ({ticketId}) created");
        });

        app.MapPut($"{ApiRoutes.Ticket.Update}/{{id}}", async (int id, TicketRequest request) =>
        {
            Ticket ticket = new Ticket()
            {
                Id = id,
                Name = request.Name,
                Type = request.Type,
                Expiry = request.Expiry
            };

            int rowsUpdated = await ticketService.UpdateTicketAsync(ticket);

            if (rowsUpdated == 0)
            {
                return Results.NotFound($"Ticket ({id}) not found.");
            }

            return Results.Ok($"Ticket ({id}) updated.");
        });

        app.MapDelete($"{ApiRoutes.Ticket.Delete}/{{id}}", async (int id) =>
        {
            int rowsUpdated = await ticketService.DeleteTicketAsync(id);

            if (rowsUpdated == 0)
            {
                return Results.NotFound($"Ticket ({id}) not found.");
            }

            return Results.Ok($"Ticket ({id}) deleted.");
        });
        #endregion


        app.Run();
    }
}
