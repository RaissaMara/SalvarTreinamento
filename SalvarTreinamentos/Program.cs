using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SalvarTreinamentos.Data;
using SalvarTreinamentos.Interfaces;
using SalvarTreinamentos.Models;
using SalvarTreinamentos.Services;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

//Habilita os Controlles
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProfissionalService, ProfissionalService>();
builder.Services.AddScoped<IServicoService, ServicoService>();
builder.Services.AddScoped<ISolicitacaoService, SolicitacaoService>();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("formularios", limiterOptions =>
    {
        limiterOptions.PermitLimit = 10;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueLimit = 0;
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddIdentityApiEndpoints<Usuario>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();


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

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

//Mapeia os Controllers
app.MapControllers();

app.MapGroup("/api/usuarios")
    .MapIdentityApi<Usuario>();

app.Run();
