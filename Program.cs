var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (MinimalAPI.DTOs.LoginDTO loginDTO) =>
{
    if (loginDTO.email == "adm@teste.com" && loginDTO.senha == "123456")
    {
        return Results.Ok("Login com sucesso!");
    }

    else

        return Results.Unauthorized();
});

app.Run();

public class LoginDTO
{
    public string email { get; set; } = default!;
    public string senha { get; set; } = default!;
}


