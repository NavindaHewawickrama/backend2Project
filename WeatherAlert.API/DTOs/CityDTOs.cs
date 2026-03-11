using System.ComponentModel.DataAnnotations;

namespace WeatherAlert.API.DTOs;

public class CreateCityDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string Country { get; set; } = string.Empty;
}

public class CityResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}