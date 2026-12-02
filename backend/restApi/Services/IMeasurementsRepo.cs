namespace restApi.Services;

public interface IMeasurementsRepo
{
    int Count { get; }

    Measurement AddMeasurement(Measurement measurement);
    IEnumerable<Measurement> GetAllMeasurements(int? startTime = null, int? endTime = null, string? sortBy = null);
    Measurement? GetMeasurementById(int id);
    Measurement? UpdateMeasurement(int id, Measurement value);
    Measurement? DeleteMeasurement(int id);

    IEnumerable<Measurement> GetMeasurementsByPeriod(int startTime, int endTime);
    MeasurementStatistics? GetStatisticsByPeriod(int startTime, int endTime);
}