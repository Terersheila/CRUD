using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
private static readonly List<GameDto> games = [
    new GameDto(
        1, 
        "Street Chaser", 
        "Racing", 
        59.99M, 
        new DateOnly(2016, 12, 5)),
    new GameDto(
        2,
        "Cyberpunk 2077", 
        "Fighting", 
        49.99M, 
        new DateOnly(2020, 12, 10)),
    new GameDto(
        3, 
        "Red Dead Redemption 2", 
        "Action", 
        39.99M, 
        new DateOnly(2018, 10, 26))
];

}
