namespace restApi.Services
{
    public class MeasurementsRepoList : IMeasurementsRepo
    {
        private List<Measurement> _measurements;
        private int _nextId = 1;
        public int Count { get { return _measurements.Count; } }
        public MeasurementsRepoList()
        {
            _measurements = new List<Measurement>();
        }

        public IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, int? endTime = null, string? sortBy = null)
        {
            var query = _measurements.AsQueryable();

            if (startTime.HasValue)
            {
                query = query.Where(m => m.Time >= startTime.Value);
            }

            if (endTime.HasValue)
            {
                query = query.Where(m => m.Time <= endTime.Value);
            }

            switch (sortBy)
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

            return query.ToList();
        }

        public Measurement? GetMeasurementById(int id)
        {
            return _measurements.FirstOrDefault(m => m.Id == id);
        }

        public Measurement AddMeasurement(Measurement measurement)
        {
            if (measurement == null)
            {
                throw new ArgumentNullException(nameof(measurement));
            }
            measurement.Id = _nextId++;
            _measurements.Add(measurement);
            return measurement;
        }

        public Measurement? UpdateMeasurement(int id, Measurement value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            Measurement? existingMeasurement = GetMeasurementById(id);
            if (existingMeasurement == null)
            {
                return null;
            }
            existingMeasurement.Time = value.Time;
            existingMeasurement.Temperature = value.Temperature;
            existingMeasurement.Humidity = value.Humidity;
            return existingMeasurement;
        }

        public Measurement? DeleteMeasurement(int id)
        {
            Measurement? existingMeasurement = GetMeasurementById(id);
            if (existingMeasurement == null)
            {
                return null;
            }
            _measurements.Remove(existingMeasurement);
            return existingMeasurement;
        }

        public IEnumerable<Measurement> GetMeasurementsByPeriod(int startTime, int endTime)
        {
            return GetAllMeasurements()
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
    }
}
