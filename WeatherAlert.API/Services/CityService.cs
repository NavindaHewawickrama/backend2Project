using Microsoft.EntityFrameworkCore;
using WeatherAlert.API.Data;
using WeatherAlert.API.DTOs;
using WeatherAlert.API.Models;

namespace WeatherAlert.API.Services;

public class CityService : ICityService
{
    private readonly AppDbContext _context;

    public CityService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CityResponseDto>> GetUserCitiesAsync(int userId)
    {
        return await _context.Cities
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .Select(c => new CityResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Country = c.Country,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CityResponseDto?> GetCityByIdAsync(int id, int userId)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (city == null) return null;

        return new CityResponseDto
        {
            Id = city.Id,
            Name = city.Name,
            Country = city.Country,
            CreatedAt = city.CreatedAt
        };
    }

    public async Task<CityResponseDto> CreateCityAsync(int userId, CreateCityDto dto)
    {
        var city = new City
        {
            Name = dto.Name,
            Country = dto.Country,
            UserId = userId
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync();

        return new CityResponseDto
        {
            Id = city.Id,
            Name = city.Name,
            Country = city.Country,
            CreatedAt = city.CreatedAt
        };
    }

    public async Task<bool> DeleteCityAsync(int id, int userId)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (city == null) return false;

        _context.Cities.Remove(city);
        await _context.SaveChangesAsync();
        return true;
    }
}