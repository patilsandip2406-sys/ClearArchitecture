using CleanArch.API.Middleware;
using CleanArch.Application.Commands;
using CleanArch.Application.Handlers;
using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure;
using CleanArch.Infrastructure.Repositories;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
ConfigurationManager configuration = builder.Configuration;


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Application services
//builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
//builder.Services.AddMediatR(cfg => cfg.RequestExceptionActionProcessorStrategy(typeof(CreateTodoCommand).Assembly));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ICardHolderRepository, CardHolderRepository>();

builder.Services.AddMediatR(typeof(CreateTodoHandler).Assembly);
builder.Services.AddMediatR(typeof(CreateTodoCommand).Assembly);
builder.Services.AddMediatR(typeof(CardHolderHandler).Assembly);
builder.Services.AddMediatR(typeof(CardHolderCommand).GetTypeInfo().Assembly);

//builder.Services.AddMediatR(AppDomain.CurrentDomain.GetAssemblies());

//builder.Services.AddMediatR(cfg =>
//    cfg.RegisterServicesFromAssemblies(typeof(CreateTodoHandler).Assembly)
//);

// Infrastructure DI
builder.Services.AddInfrastructure(configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();