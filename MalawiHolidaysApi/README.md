# Malawi Holidays API

A reliable, open-source API for Malawian public holidays. Built for fintechs, banks, payroll systems, and any application that needs accurate holiday data.

## Why This Exists

Malawian businesses need a single source of truth for public holidays. This API provides:
- ✅ All permanent statutory holidays
- ✅ Temporary presidential proclamations
- ✅ Simple REST endpoints
- ✅ Self-hostable with included database seeds
- ✅ Free and open source

## Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/Victor-M16/MalawiHolidaysApi.git
cd MalawiHolidaysApi

# Restore dependencies
dotnet restore

# Run the API
dotnet run

# API will be available at http://localhost:5212
# Swagger docs at http://localhost:5212/swagger
```

The database will be automatically created and seeded on first run.

## API Endpoints

### Check if a date is a holiday
```http
GET /holidays/2025-12-25
```

**Response:**
```json
{
  "date": "2025-12-25T00:00:00Z",
  "isHoliday": true,
  "holidayName": "Christmas Day"
}
```

### Get upcoming holidays
```http
GET /holidays/upcoming?count=5
```

**Response:**
```json
[
  {
    "id": 10,
    "date": "2025-12-25T00:00:00Z",
    "name": "Christmas Day",
    "type": "Permanent",
    "description": "Christian celebration of the birth of Jesus",
    "isRecurring": true
  }
]
```

### Get all holidays for a year
```http
GET /holidays/year/2025
```

### Get all holidays (with optional filtering)
```http
GET /holidays?type=Permanent
```

## Malawian Public Holidays

### Permanent Holidays (2025)
- **January 1** - New Year's Day
- **January 15** - John Chilembwe Day
- **March 3** - Martyrs' Day
- **April 18** - Good Friday
- **April 21** - Easter Monday
- **May 1** - Labour Day
- **May 14** - Kamuzu Day
- **July 6** - Independence Day
- **October 15** - Mother's Day
- **December 25** - Christmas Day
- **December 26** - Boxing Day

### Temporary Holidays
Temporary holidays (presidential proclamations) can be added via the database or API.

## Self-Hosting

### Using the SQLite Database

The API uses SQLite by default. The database file (`holidays.db`) is automatically created and seeded.

To use the database in your own application:

```bash
# Copy the seeded database
cp holidays.db /your/project/path/
```

### Docker Deployment

```dockerfile
# Dockerfile included in repo
docker build -t malawi-holidays-api .
docker run -p 8080:8080 malawi-holidays-api
```

## Project Structure

```
MalawiHolidaysApi/
├─ Models/              # Holiday data models
├─ Data/                # EF Core DbContext and seeds
├─ Services/            # Business logic
├─ DTOs/                # API response models
├─ Program.cs           # Minimal API setup
└─ holidays.db          # SQLite database (auto-generated)
```

## Database Schema

```sql
CREATE TABLE Holidays (
    Id INTEGER PRIMARY KEY,
    Date DATETIME NOT NULL,
    Name TEXT NOT NULL,
    Type TEXT NOT NULL,  -- 'Permanent' or 'Temporary'
    Description TEXT,
    IsRecurring BOOLEAN,
    RecurringMonth INTEGER,
    RecurringDay INTEGER,
    CreatedAt DATETIME
);

CREATE INDEX IX_Holidays_Date ON Holidays(Date);
```

## Contributing

Contributions are welcome! To add a temporary holiday or update data:

1. Fork the repository
2. Update `Data/HolidayContext.cs` with the new holiday
3. Submit a pull request

## Roadmap

- [ ] Admin endpoint for adding temporary holidays
- [ ] CSV/JSON export of seed data
- [ ] Recurring holiday calculation for future years
- [ ] Integration tests
- [ ] PostgreSQL support option

## Who's Using This?

If you're using this API, let us know! Open an issue to be added to this list.

## License

MIT License - see [LICENSE](LICENSE) for details.

## Contact

Questions? Open an issue or reach out at [vcmjimapemba@gmail.com]

---

**Note:** Holiday dates for movable holidays (Easter, etc.) are accurate for 2025. For future years, additional seeds will be added.