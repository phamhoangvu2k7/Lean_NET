namespace GameStore.Dtos;

public record class GameDetailsDto
(
    int Id,
    string Name,
    int GenreId,
    double Price,
    DateOnly ReleaseDate
);
