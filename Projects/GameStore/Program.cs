using GameStore.api;
using GameStore.Api;
using GameStore.data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddGameStoreDb();

var app = builder.Build();

app.MapGamesEndpoints();

app.MapGenreEndpoints();

app.MigrateDb();

app.Run();
