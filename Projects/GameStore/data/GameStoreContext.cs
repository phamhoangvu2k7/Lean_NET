using System;
using GameStore.models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genres> Genres => Set<Genres>();

}
