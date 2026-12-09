namespace restApi.Services;

public interface IMeasurementsRepo
{
    int Count { get; }

    Measurement AddMeasurement(Measurement measurement);
    IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, string? timespan = null, string? sortBy = null);
    IEnumerable<Measurement> GetDailyMedians();
    Measurement? GetMeasurementById(int id);
    Measurement? UpdateMeasurement(int id, Measurement value);
    Measurement? DeleteMeasurement(int id);
}