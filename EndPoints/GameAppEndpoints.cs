using GameStore.Api.DTOS;
using System.Text.RegularExpressions;

namespace GameStore.Api.EndPoints
{
    
    public static class GameAppEndpoints
    {
        const string EndpointName = "GetGame";

        public static readonly List<GameDto> games = [
                 new(1,
                 "Street Fighter V",
                 "Fighting",
                 19.99M,
                 new DateOnly(1999,7,15)),
                 new(2,
                 "Street Fighter V",
                 "Fighting",
                 19.99M,
                 new DateOnly(1998,7,15)),
                 new(3,
                 "Street Fighter V",
                 "Fighting",
                 19.99M,
                 new DateOnly(1997,7,15)),
                 new(4,
                 "Street Fighter V",
                 "Fighting",
                 19.99M,
                 new DateOnly(1996,7,15)),
                ];

        public static void MapGameEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/games");

            //get games
            group.MapGet("", () => games);
            // get games/1

            group.MapGet("/{id}", (int id) => {

                var game = games.Find(game => game.Id == id);
                return game is null ? Results.NotFound() : Results.Ok(game);

            })
                .WithName(EndpointName);

            // post games
            group.MapPost("", (CreateGameDto newGame) =>
            {
                GameDto game = new(
                    games.Count + 1,
                    newGame.Name,
                    newGame.Genre,
                    newGame.Price,
                    newGame.ReleaseDate

                    );
                games.Add(game);
                return Results.Ok("POST HIT");
                //return Results.CreatedAtRoute(EndpointName, new {id = game.Id},game);
            });

            //update game
            group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
            {
                var index = games.FindIndex(game => game.Id == id);

                if (index == -1)
                {
                    return Results.NotFound();
                }

                games[index] = new GameDto(
                    id,
                    updatedGame.Name,
                    updatedGame.Genre,
                    updatedGame.Price,
                    updatedGame.ReleaseDate

                    );
                return Results.NoContent();

            });
            // delete game
            group.MapDelete("/{id}", (int id) =>
            {
                games.RemoveAll(game => game.Id == id);
                return Results.NoContent();
            });
        } 
    }
}
