using WebApplication1.Services;
var builder = WebApplication.CreateBuilder(args);
// Adiciona suporte a Controllers

builder.Services.AddControllers();

builder.Services.AddScoped<PizzaService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();

// gera a documentacao da API
builder.Services.AddSwaggerGen();

// constroi a aplicacao
var app = builder.Build();

// habilita o swwager
app.UseSwagger();
app.UseSwaggerUI();


// Mapeia todos os controllers, sem ela iria ignorar os controllers
app.MapControllers();

app.Run();
