using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeatherAlert.API.DTOs;
using WeatherAlert.API.Services;

namespace WeatherAlert.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(ICityService cityService)
    {
        _cityService = cityService;
    }

    private int GetUserId() => 
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    [HttpGet]
    public async Task<IActionResult> GetMyCities()
    {
        var cities = await _cityService.GetUserCitiesAsync(GetUserId());
        return Ok(cities);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCity(int id)
    {
        var city = await _cityService.GetCityByIdAsync(id, GetUserId());
        return city == null ? NotFound() : Ok(city);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCity(CreateCityDto dto)
    {
        var city = await _cityService.CreateCityAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetCity), new { id = city.Id }, city);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCity(int id)
    {
        var deleted = await _cityService.DeleteCityAsync(id, GetUserId());
        return deleted ? NoContent() : NotFound();
    }
}