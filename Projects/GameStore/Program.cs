using GameStore.Api;
using GameStore.data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();

var connectionString = builder.Configuration.GetConnectionString("GameStore")
    ?? throw new InvalidOperationException("Connection string 'GameStore' not found.");

builder.Services.AddSqlServer<GameStoreContext>(connectionString);

var app = builder.Build();

app.MapGamesEndpoints();

app.MigrateDb();

app.Run();
