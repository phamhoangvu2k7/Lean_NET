using System;
using GameStore.models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("GameStore")
            ?? throw new InvalidOperationException("Connection string 'GameStore' not found.");

        builder.Services.AddSqlServer<GameStoreContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genres>().Any())
                {
                    context.Set<Genres>().AddRange(
                        new Genres { Name = "Fighting" },
                        new Genres { Name = "RPG" },
                        new Genres { Name = "Platformer" },
                        new Genres { Name = "Racing" },
                        new Genres { Name = "Sports" }
                    );
                    context.SaveChanges();
                }
            })
        );
    }

}
