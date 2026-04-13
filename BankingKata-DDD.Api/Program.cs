using BankingKata_DDD.Application.UseCases;
using BankingKata_DDD.Domain.Ports;
using BankingKata_DDD.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:5000");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBankAccountRepository, InMemoryBankAccountRepository>();
builder.Services.AddScoped<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddScoped<ISavingsAccountRepository, InMemorySavingsAccountRepository>();

builder.Services.AddScoped<BankAccountService>();
builder.Services.AddScoped<SavingsAccountService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();