using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;

public record GameDto(
    int Id,
    [Required][StringLength(50)] string Name,
    [Required][StringLength(20)] string Genre,
    [Range(1, 100)] double Price,
    DateOnly ReleaseDate
);
