using System.Globalization;
using System.Text.Json.Serialization;
using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Application.Services;
using GestaoObrigacoes.Domain.Interfaces;
using GestaoObrigacoes.Infrastructure.Data;
using GestaoObrigacoes.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

// Cultura invariável para model binding (decimal com ponto, datas ISO).
// A exibição em pt-BR é feita nas Views (ver Helpers/Formatacao.cs).
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// MVC + API (enums serializados como texto no JSON)
builder.Services
    .AddControllersWithViews(options =>
    {
        // Mensagens padrão de model binding em português
        var msg = options.ModelBindingMessageProvider;
        msg.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
        msg.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
        msg.SetValueMustNotBeNullAccessor(campo => $"O campo {campo} é obrigatório.");
        msg.SetMissingBindRequiredValueAccessor(campo => $"O campo {campo} é obrigatório.");
    })
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// EF Core + PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injeção de dependência — Repositórios (Infrastructure) e Serviços (Application)
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IObrigacaoRepository, ObrigacaoRepository>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IObrigacaoService, ObrigacaoService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gestão de Obrigações — API",
        Version = "v1",
        Description = "API REST do escritório contábil: Empresas (1) → Obrigações (N)."
    });
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
