using Microsoft.EntityFrameworkCore;

namespace restApi.Services;

public class MeasurementsRepoDbEfCore : IMeasurementsRepo
{
    private readonly MeasurementsDbContext _context;

    public MeasurementsRepoDbEfCore(MeasurementsDbContext context)
    {
        _context = context;
    }

    public int Count => _context.Measurements.Count();

    public Measurement AddMeasurement(Measurement measurement)
    {
        ArgumentNullException.ThrowIfNull(measurement);
        _context.Measurements.Add(measurement);
        _context.SaveChanges();
        return measurement;
    }

    public Measurement? DeleteMeasurement(int id)
    {
        Measurement? measurement = GetMeasurementById(id);
        if (measurement == null)
        {
            return null;
        }

        _context.Measurements.Remove(measurement);
        _context.SaveChanges();
        return measurement;
    }

    private static readonly TimeZoneInfo LocalZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    private static DateTimeOffset ToLocal(long unixSeconds)
    {
        return TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeSeconds(unixSeconds), LocalZone);
    }

    // Slutgrænsen (eksklusiv) for et tidsrum der starter ved startTime
    private static long GetEndTime(int startTime, string timespan)
    {
        DateTime start = ToLocal(startTime).DateTime;
        DateTime end = timespan switch
        {
            "day" => start.AddDays(1),
            "week" => start.AddDays(7),
            "month" => start.AddMonths(1),
            "year" => start.AddYears(1),
            _ => throw new ArgumentException("Invalid timespan. Valid values are: day, week, month, year.", nameof(timespan))
        };
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(end, LocalZone)).ToUnixTimeSeconds();
    }

    private static Measurement GetMedian(IReadOnlyList<Measurement> measurements)
    {
        var sorted = measurements.OrderBy(m => m.Temperature).ToList();
        int count = sorted.Count;

        if (count % 2 == 0)
        {
            return new Measurement
            {
                Time = sorted[count / 2].Time,
                Temperature = (sorted[count / 2 - 1].Temperature + sorted[count / 2].Temperature) / 2,
                Humidity = (sorted[count / 2 - 1].Humidity + sorted[count / 2].Humidity) / 2
            };
        }

        return sorted[count / 2];
    }

    private static IEnumerable<Measurement> GetMediansByPeriod(IEnumerable<Measurement> measurements, string timespan)
    {
        Func<DateTimeOffset, int> slot = timespan switch
        {
            "day" => d => d.Hour,
            "week" => d => (int)d.DayOfWeek,
            "month" => d => d.Day,
            "year" => d => d.Month,
            _ => throw new ArgumentException("Invalid timespan. Valid values are: day, week, month, year.", nameof(timespan))
        };

        return measurements
            .GroupBy(m => slot(ToLocal(m.Time)))
            .OrderBy(g => g.Key)
            .Select(g => GetMedian(g.ToList()))
            .ToList();
    }

    public IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, string? timespan = null, string? sortBy = null)
    {
        string? normalized = timespan?.ToLower().Trim();
        IQueryable<Measurement> query = _context.Measurements.AsQueryable();

        if (startTime.HasValue)
        {
            query = query.Where(m => m.Time >= startTime.Value);

            if (!string.IsNullOrWhiteSpace(normalized))
            {
                long endTime = GetEndTime(startTime.Value, normalized);
                query = query.Where(m => m.Time < endTime);
            }
        }

        IEnumerable<Measurement> results = query;

        if (!string.IsNullOrWhiteSpace(normalized))
        {
            results = GetMediansByPeriod(results, normalized);
        }

        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            results = sortBy.ToLower().Trim() switch
            {
                "time" or "timeasc" => results.OrderBy(m => m.Time),
                "timedesc" => results.OrderByDescending(m => m.Time),
                "temperature" or "temperatureasc" or "temparatureasc" => results.OrderBy(m => m.Temperature),
                "temperaturedesc" => results.OrderByDescending(m => m.Temperature),
                "humidity" or "humidityasc" => results.OrderBy(m => m.Humidity),
                "humiditydesc" => results.OrderByDescending(m => m.Humidity),
                _ => results
            };
        }

        return results.ToList();
    }

    // Én måling pr. dag (dagens median, dansk tid)
    public IEnumerable<Measurement> GetDailyMedians()
    {
        return _context.Measurements
            .AsNoTracking()
            .ToList()
            .GroupBy(m => ToLocal(m.Time).Date)
            .OrderBy(g => g.Key)
            .Select(g => GetMedian(g.ToList()))
            .ToList();
    }

    public Measurement? GetMeasurementById(int id)
    {
        return _context.Measurements.FirstOrDefault(m => m.Id == id);
    }

    public Measurement? UpdateMeasurement(int id, Measurement value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Measurement? measurement = GetMeasurementById(id);
        if (measurement == null)
        {
            return null;
        }

        measurement.Time = value.Time;
        measurement.Temperature = value.Temperature;
        measurement.Humidity = value.Humidity;
        _context.SaveChanges();
        return measurement;
    }
}