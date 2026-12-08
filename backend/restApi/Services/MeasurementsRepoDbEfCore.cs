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

    private static Measurement GetMedian(IReadOnlyList<Measurement> measurements)
    {
        var sorted = measurements.OrderBy(m => m.Temperature).ToList();
        int count = sorted.Count;

        if (count % 2 == 0)
        {
            return new Measurement
            {
                Temperature = (sorted[count / 2 - 1].Temperature + sorted[count / 2].Temperature) / 2,
                Humidity = (sorted[count / 2 - 1].Humidity + sorted[count / 2].Humidity) / 2
            };
        }

        return sorted[count / 2];
    }

    private static IEnumerable<Measurement> GetMediansByPeriod(IEnumerable<Measurement> measurements, string timespan)
    {
        List<Measurement> materialised = measurements.ToList();
        if (materialised.Count == 0)
        {
            yield break;
        }

        string normalized = timespan.ToLower().Trim();
        switch (normalized)
        {
            case "day":
                for (int hour = 0; hour < 24; hour++)
                {
                    var group = materialised
                        .Where(m => DateTimeOffset.FromUnixTimeSeconds(m.Time).Hour == hour)
                        .ToList();
                    if (group.Count > 0)
                    {
                        yield return GetMedian(group);
                    }
                }
                break;

            case "week":
                for (int dayOfWeek = 0; dayOfWeek < 7; dayOfWeek++)
                {
                    var group = materialised
                        .Where(m => (int)DateTimeOffset.FromUnixTimeSeconds(m.Time).DayOfWeek == dayOfWeek)
                        .ToList();
                    if (group.Count > 0)
                    {
                        yield return GetMedian(group);
                    }
                }
                break;

            case "month":
                var firstDate = DateTimeOffset.FromUnixTimeSeconds(materialised[0].Time);
                int daysInMonth = DateTime.DaysInMonth(firstDate.Year, firstDate.Month);
                for (int day = 1; day <= daysInMonth; day++)
                {
                    var group = materialised
                        .Where(m => DateTimeOffset.FromUnixTimeSeconds(m.Time).Day == day)
                        .ToList();
                    if (group.Count > 0)
                    {
                        yield return GetMedian(group);
                    }
                }
                break;

            case "year":
                for (int month = 1; month <= 12; month++)
                {
                    var group = materialised
                        .Where(m => DateTimeOffset.FromUnixTimeSeconds(m.Time).Month == month)
                        .ToList();
                    if (group.Count > 0)
                    {
                        yield return GetMedian(group);
                    }
                }
                break;

            default:
                throw new ArgumentException("Invalid timespan. Valid values are: day, week, month, year.", nameof(timespan));
        }
    }

    public IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, string? timespan = null, string? sortBy = null)
    {
        timespan ??= "day";
        IQueryable<Measurement> query = _context.Measurements.AsQueryable();

        if (startTime.HasValue)
        {
            query = query.Where(m => m.Time >= startTime.Value);
        }

        IEnumerable<Measurement> results = query;

        if (!string.IsNullOrWhiteSpace(timespan))
        {
            results = GetMediansByPeriod(results, timespan);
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