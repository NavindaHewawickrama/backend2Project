using WeatherAlert.API.DTOs;

namespace WeatherAlert.API.Services;

public interface ICityService
{
    Task<IEnumerable<CityResponseDto>> GetUserCitiesAsync(int userId);
    Task<CityResponseDto?> GetCityByIdAsync(int id, int userId);
    Task<CityResponseDto> CreateCityAsync(int userId, CreateCityDto dto);
    Task<bool> DeleteCityAsync(int id, int userId);
}