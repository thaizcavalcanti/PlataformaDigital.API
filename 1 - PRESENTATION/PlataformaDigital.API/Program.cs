using Microsoft.EntityFrameworkCore;
using PlataformaDigital.Application.Interfaces;
using PlataformaDigital.Application.Services;
using PlataformaDigital.Infra.Data.Contexts;
using PlataformaDigital.Infra.Data.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AdicionarInfraestrutura(builder.Configuration);
builder.Services.AddScoped<IServicoAssinante, ServicoAssinante>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PlataformaDigitalContext>();
    context.Database.Migrate(); //Aplica as migrations na inicialização sem precisar ter que rodar na mão. 
    //Em produção, migrações são aplicadas separadamente. 
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
