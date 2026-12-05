using GameStore;
using GameStore.Data;
using GameStore.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.AddGameStoreDb();

var app = builder.Build();

app.MapGenresEndpoints();
app.MapGamesEndpoints();

app.MigrateDb();

app.Run();
