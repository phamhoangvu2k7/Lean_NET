namespace GameStore.Dtos;

public record CreateGameDto(
    string Name,
    string Genre,
    double Price,
    DateOnly ReleaseDate
);
