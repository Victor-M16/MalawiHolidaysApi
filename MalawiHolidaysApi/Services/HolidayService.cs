// Services/HolidayService.cs
using Microsoft.EntityFrameworkCore;
using MalawiHolidaysApi.Data;
using MalawiHolidaysApi.DTOs;
using MalawiHolidaysApi.Models;

namespace MalawiHolidaysApi.Services;

public interface IHolidayService
{
    Task<HolidayCheckResponse> IsHolidayAsync(DateTime date);
    Task<IEnumerable<HolidayResponse>> GetUpcomingHolidaysAsync(int count = 10);
    Task<IEnumerable<HolidayResponse>> GetHolidaysByYearAsync(int year);
    Task<IEnumerable<HolidayResponse>> GetAllHolidaysAsync(HolidayType? type = null);
}

public class HolidayService : IHolidayService
{
    private readonly HolidayContext _context;

    public HolidayService(HolidayContext context)
    {
        _context = context;
    }

    public async Task<HolidayCheckResponse> IsHolidayAsync(DateTime date)
    {
        var dateOnly = date.Date;
        
        var holiday = await _context.Holidays
            .Where(h => h.Date.Date == dateOnly)
            .FirstOrDefaultAsync();

        return new HolidayCheckResponse(
            Date: dateOnly,
            IsHoliday: holiday != null,
            HolidayName: holiday?.Name
        );
    }

    public async Task<IEnumerable<HolidayResponse>> GetUpcomingHolidaysAsync(int count = 10)
    {
        var today = DateTime.UtcNow.Date;
        
        var holidays = await _context.Holidays
            .Where(h => h.Date >= today)
            .OrderBy(h => h.Date)
            .Take(count)
            .ToListAsync();

        return holidays.Select(MapToResponse);
    }

    public async Task<IEnumerable<HolidayResponse>> GetHolidaysByYearAsync(int year)
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31);
        
        var holidays = await _context.Holidays
            .Where(h => h.Date >= startDate && h.Date <= endDate)
            .OrderBy(h => h.Date)
            .ToListAsync();

        return holidays.Select(MapToResponse);
    }

    public async Task<IEnumerable<HolidayResponse>> GetAllHolidaysAsync(HolidayType? type = null)
    {
        var query = _context.Holidays.AsQueryable();

        if (type.HasValue)
        {
            query = query.Where(h => h.Type == type.Value);
        }

        var holidays = await query
            .OrderBy(h => h.Date)
            .ToListAsync();

        return holidays.Select(MapToResponse);
    }

    private static HolidayResponse MapToResponse(Holiday holiday)
    {
        return new HolidayResponse(
            Id: holiday.Id,
            Date: holiday.Date,
            Name: holiday.Name,
            Type: holiday.Type.ToString(),
            Description: holiday.Description,
            IsRecurring: holiday.IsRecurring
        );
    }
}