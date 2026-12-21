using Microsoft.EntityFrameworkCore;
using SalvarTreinamentos.Data;

var builder = WebApplication.CreateBuilder(args);

//Habilita os Controlles
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();


//Perimite abrir o index.html da raiz
app.UseDefaultFiles();

//Permite carregar HTML, CSS, JS e imagens
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Redirecionamento HTTPS
app.UseHttpsRedirection();

app.UseAuthorization();

//Mapeia os Controllers
app.MapControllers();

app.Run();
