namespace restApi.Services;

public class MeasurementsRepoDbEfCore : IMeasurementsRepo
{
    private readonly MeasurementsDbContext _context;
    public MeasurementsRepoDbEfCore(MeasurementsDbContext context)
    {
        _context = context;
    }
    public int Count { get { return _context.Measurements.Count(); } }

    public Measurement AddMeasurement(Measurement measurement)
    {
        if (measurement == null)
        {
            throw new ArgumentNullException(nameof(measurement));
        }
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

    public IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, int? endTime = null, string? sortBy = null)
    {
        //Apply filtering based on startDate and endDate
        IQueryable<Measurement> query = _context.Measurements.AsQueryable();

        if (startTime.HasValue)
        {
            query = query.Where(m => m.Time >= startTime.Value);
        }

        if (endTime.HasValue)
        {
            query = query.Where(m => m.Time <= endTime.Value);
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            switch (sortBy.ToLower().Trim())
            {
                case "time" or "timeasc":
                    query = query.OrderBy(m => m.Time);
                    break;
                case "timedesc":
                    query = query.OrderByDescending(m => m.Time);
                    break;
                case "temperature" or "temparatureasc":
                    query = query.OrderBy(m => m.Temperature);
                    break;
                case "temperaturedesc":
                    query = query.OrderByDescending(m => m.Temperature);
                    break;
                case "humidity" or "humidityasc":
                    query = query.OrderBy(m => m.Humidity);
                    break;
                case "humiditydesc":
                    query = query.OrderByDescending(m => m.Humidity);
                    break;
            }
        }
        return query.ToList();
    }

	public IEnumerable<Measurement> GetMeasurementsByPeriod(int startTime, int endTime)
	{
		return _context.Measurements
			.Where(m => m.Time >= startTime && m.Time <= endTime)
			.ToList();
	}
	public MeasurementStatistics? GetStatisticsByPeriod(int startTime, int endTime)
	{
		var measurements = GetMeasurementsByPeriod(startTime, endTime).ToList();

		if (!measurements.Any())
		{
			return null;
		}

		return new MeasurementStatistics
		{
			MinTemperature = measurements.Min(m => m.Temperature),
			MaxTemperature = measurements.Max(m => m.Temperature),
			AverageTemperature = measurements.Average(m => m.Temperature),

			MinHumidity = measurements.Min(m => m.Humidity),
			MaxHumidity = measurements.Max(m => m.Humidity),
			AverageHumidity = measurements.Average(m => m.Humidity)
		};
	}
	public Measurement? GetMeasurementById(int id)
    {
        return _context.Measurements.FirstOrDefault(m => m.Id == id);
    }

    public Measurement? UpdateMeasurement(int id, Measurement value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }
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
