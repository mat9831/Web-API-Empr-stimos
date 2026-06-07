using ConsignadoApi.Data;
using Microsoft.EntityFrameworkCore;
using NSwag.AspNetCore;
using NSwag;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "v1";
    config.Title = "Web API Empréstimos";
    config.Version = "v1.0";
    config.Description = "API para gestão de propostas de emprestimo Pessoal.";
});

var app = builder.Build();

app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseReDoc(settings =>
    {
        settings.Path = "/redoc";
        settings.DocumentTitle = "Web API Consignado";
        settings.DocumentPath = "/swagger/v1/swagger.json";
    });
}

app.MapGet("/", () => Results.Redirect("/index.html"))
   .ExcludeFromDescription();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();