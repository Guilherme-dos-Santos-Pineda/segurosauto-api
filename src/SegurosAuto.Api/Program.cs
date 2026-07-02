using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SegurosAuto.Api.Data;
using SegurosAuto.Api.Middleware;
using SegurosAuto.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IApoliceService, ApoliceService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SegurosAuto API",
        Version = "v1",
        Description = "Cadastro e controle de apólices de seguro automóvel."
    });

    // Usa os comentários XML dos controllers na documentação.
    var xml = Path.Combine(AppContext.BaseDirectory, "SegurosAuto.Api.xml");
    if (File.Exists(xml))
        options.IncludeXmlComments(xml);
});

var app = builder.Build();

// Aplica as migrations pendentes ao subir, pra não depender de rodar comando à parte.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseMiddleware<TratamentoDeErrosMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

// Serve o front-end estático de wwwroot.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
