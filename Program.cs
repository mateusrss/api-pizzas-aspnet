using WebApplication1.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Adiciona suporte a Controllers
string ChaveSecreta = "52a9fdd3-ff34-4ac0-b1bb-ff981a6f4f5b";
builder.Services.AddControllers();

builder.Services.AddScoped<PizzaService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();

// gera a documentacao da API
builder.Services.AddSwaggerGen();

// criando o Jwt 
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters= new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "Api_Pizza",
        ValidAudience = "Your_Application",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ChaveSecreta))
    };
});

// constroi a aplicacao
var app = builder.Build();

// habilita o swwager
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
// Mapeia todos os controllers, sem ela iria ignorar os controllers
app.MapControllers();

app.Run();
