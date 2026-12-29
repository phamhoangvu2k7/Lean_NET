using GameStore.Api;
using GameStore.data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();

var connectionString = "Data Source=GameStore.db";
builder.Services.AddSqlServer<GameStoreContext>(connectionString);

var app = builder.Build();

app.MapGamesEndpoints();
app.Run();
