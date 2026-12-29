using System;

namespace GameStore.models;

public class Game
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public Genres? Genre { get; set; }

    public int GenreId { get; set; }

    public double Price { get; set; }

    public DateOnly ReleaseDate { get; set; }
}
