using FinancePlanner.Api;
using FinancePlanner.Api.Application.Interfaces;
using FinancePlanner.Api.Application.Services;
using FinancePlanner.Api.Infrastructure;
using FinancePlanner.Api.Infrastructure.Context;
using FinancePlanner.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var configuration = builder.Configuration.Get<AppSettings>();

builder.Services
    .AddOptionsWithValidateOnStart<AppSettings>()
    .Bind(builder.Configuration)
    .Validate(
        settings => !string.IsNullOrWhiteSpace(
            settings.ConnectionStrings.PostgresConnection),
        "Database connection string is required");

builder.Services.AddDbContext<FinanceDbContext>((sp, options) =>
{
    var settings = sp.GetRequiredService<IOptions<AppSettings>>().Value;

    options.UseNpgsql(settings.ConnectionStrings.PostgresConnection);
});

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<TransactionService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    await using var scope = app.Services.CreateAsyncScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<FinanceDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
