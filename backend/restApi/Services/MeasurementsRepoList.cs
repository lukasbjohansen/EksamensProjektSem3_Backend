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

        public IEnumerable<Measurement> GetAllMeasurements()
        {
            return _measurements.AsReadOnly();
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
    }
}
