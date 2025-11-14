namespace MalawiHolidaysApi.DTOs;

public record HolidayResponse(
    int Id,
    DateTime Date,
    string Name,
    string Type,
    string? Description,
    bool IsRecurring
);

public record HolidayCheckResponse(
    DateTime Date,
    bool IsHoliday,
    string? HolidayName
);
