using GameStore.Data;
using GameStore.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GameStore;

public static class GamesEndpoints
{
    const string GetGameEndpoint = "GetGame";
    private static readonly List<GameSummaryDto> games = [
        new(1, "Street Fighter II", "Fighting", 19.99M, new DateOnly(1992, 7, 15)),
        new(2, "Final Fantasy VII Rebirth", "RPG", 69.99M, new DateOnly(2024, 2, 29)),
        new(3, "Astro Bot", "Platformer", 59.99M, new DateOnly(2024, 9, 6))
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        
        group.MapGet(
            pattern: "/",
            handler: async (GameStoreContext dbContext) => 
                await dbContext.Games.Include(game => game.Genre)
                    .Select(
                        game => new GameSummaryDto(
                            game.Id,
                            game.Name,
                            game.Genre!.Name,
                            game.Price,
                            game.ReleaseDate
                        )
                    )
                    .AsNoTracking()
                    .ToListAsync()
                );

        group.MapGet(
            pattern: "/{id}",
            handler: async (int id, GameStoreContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id); 
                
            return game is null ? Results.NotFound() : Results.Ok(
                new GameDetailsDto(
                    Id: game.Id,
                    Name: game.Name,
                    GenreId: game.GenreId,
                    Price: game.Price,
                    ReleaseDate: game.ReleaseDate
                )
            );
        }).WithName(GetGameEndpoint);

        group.MapPost(
            pattern: "/",
            handler: async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = new(){
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Add(game);
            await dbContext.SaveChangesAsync();

            GameDetailsDto gameDto = new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute(
                routeName: GetGameEndpoint,
                routeValues: new {id = gameDto.Id},
                value: gameDto);
        });

        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1) return Results.NotFound();

            games[index] = new GameSummaryDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });
    }
}
