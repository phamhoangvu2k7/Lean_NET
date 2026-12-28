namespace GameStore.Dtos;

public record UpdateGameDto(
    string Name,
    string Genre,
    double Price,
    DateOnly ReleadseDate
);
