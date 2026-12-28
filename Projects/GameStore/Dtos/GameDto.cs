namespace GameStore.Dtos;

public record GameDto(
    int Id,
    string Name,
    string Genre,
    double Price,
    DateOnly ReleaseDate
);
