using System;
using GameStore.data;
using GameStore.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GameStore.api;

public static class GenreEndpoints
{
    public static async void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Genres
                            .Select(genre => new GenreDto(genre.Id, genre.Name))
                            .AsNoTracking()
                            .ToListAsync()
        );
    }
}
