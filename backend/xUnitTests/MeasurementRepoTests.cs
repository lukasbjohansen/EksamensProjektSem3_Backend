using Microsoft.EntityFrameworkCore;
using restApi.Services;

namespace xUnitTests;

public class MeasurementRepoTests
{
    private IMeasurementsRepo _measurementsRepo;
    private MeasurementsDbContext _dbContext;

    public MeasurementRepoTests()
    {
        //var optionsBuilder = new DbContextOptionsBuilder<MeasurementsDbContext>();
        //// https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
        //optionsBuilder.UseSqlServer(Secret.ConnectionString);
        //// connection string structure
        ////   "Data Source=mssql7.unoeuro.com;Initial Catalog=FROM simply.com;Persist Security Info=True;User ID=FROM simply.com;Password=DB PASSWORD FROM simply.com;TrustServerCertificate=True"
        //MeasurementsDbContext _dbContext = new(optionsBuilder.Options);
        //// clean database table: remove all rows
        //_dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.Measurements");
        //_measurementsRepo = new MeasurementsRepoDbEfCore(_dbContext);
        var optionsBuilder = new DbContextOptionsBuilder<MeasurementsDbContext>();
        optionsBuilder.UseInMemoryDatabase("MeasurementsTestDb");
        _dbContext = new(optionsBuilder.Options);
        _dbContext.Database.EnsureCreated();
        _measurementsRepo = new MeasurementsRepoDbEfCore(_dbContext);
    }


    [Fact]
    public void AddMeasurement()
    {
        ////Arrange
        //Measurement measurement = new Measurement
        //{
        //    Humidity = 50.0f,
        //    Temperature = 20.0f,
        //    Time = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        //};
        ////Act
        //var result = _measurementsRepo.AddMeasurement(measurement);

        ////Assert
        //Assert.NotNull(result);
        //Assert.NotEmpty(_measurementsRepo.GetAllMeasurements());
        //Assert.Equal(measurement.Humidity, result.Humidity);
        //Assert.Equal(measurement.Temperature, result.Temperature);
        //Assert.Equal(measurement.Time, result.Time);
        //Assert.Equal(1, result.Id);
        //Assert.Equal(1, _measurementsRepo.Count);
    }
    [Fact]
    public void DeleteMeasurement()
    {
        ////Arrange
        //Measurement measurement = new Measurement
        //{
        //    Humidity = 50.0f,
        //    Temperature = 20.0f,
        //    Time = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        //};
        ////Act
        //var addedMeasurement = _measurementsRepo.AddMeasurement(measurement);
        //_measurementsRepo.DeleteMeasurement(addedMeasurement.Id);
        ////Assert
        //Assert.False(_measurementsRepo.GetAllMeasurements().Any());
    }
    //GetEndTime -
    //GetMedian -
    //GetMediansByPeriod
    [Fact]
    public void GetMediansByPeriod()
    {
        ////Arrange
        //var measurements = new List<Measurement>
        //{
        //    new Measurement { Temperature = 20.0, Humidity = 50.0, Time = (int)DateTimeOffset.UtcNow.AddDays(0).Day }, 
        //    new Measurement { Temperature = 20.0, Humidity = 50.0, Time = (int)DateTimeOffset.UtcNow.AddDays(40).Day },
        //    new Measurement { Temperature = 20.0, Humidity = 50.0, Time = (int)DateTimeOffset.UtcNow.AddDays(29).Day },
        //    new Measurement { Temperature = 20.0, Humidity = 50.0, Time = (int)DateTimeOffset.UtcNow.AddDays(10).Day },
        //    new Measurement { Temperature = 22.0, Humidity = 55.0, Time = (int)DateTimeOffset.UtcNow.AddDays(5).Day },
        //    new Measurement { Temperature = 18.0, Humidity = 60.0, Time = (int)DateTimeOffset.UtcNow.AddDays(-17).Day }
        //};
        ////Act
        //var dailyMedians = _measurementsRepo.GetAllMeasurements();
        ////Assert
        //Assert.NotEmpty(dailyMedians.Select(m => m.Time < 12 && m.Time > 0));
        //Assert.Equal(4, dailyMedians.Count());
    }
    //GetDailyMedians
    [Fact]
    public void GetDailyMedians()
    {
        ////Arrange
        //var measurements = new List<Measurement>
        //{
        //    new Measurement { Temperature = 20.0, Humidity = 50.0, Time = (int)DateTimeOffset.UtcNow.AddDays(0).Day },
        //    new Measurement { Temperature = 22.0, Humidity = 55.0, Time = (int)DateTimeOffset.UtcNow.AddDays(-1).Day },
        //    new Measurement { Temperature = 18.0, Humidity = 60.0, Time = (int)DateTimeOffset.UtcNow.AddDays(-2).Day }
        //};
        //foreach (var measurement in measurements)
        //{
        //    _measurementsRepo.AddMeasurement(measurement);
        //}
        ////Act
        //var dailyMedians = _measurementsRepo.GetDailyMedians();
        ////Assert
        //Assert.NotEmpty(dailyMedians);
        //Assert.Equal(1, dailyMedians.Select(m => m.Time == DateTime.UtcNow.Date.Day).Count());
    }
    //GetMeasurementById
    //UpdateMeasurement
    [Fact]
    public void GetMeasurementById()
    {
        //Arrange
        Measurement measurement = new Measurement
        {
            Humidity = 50.0f,
            Temperature = 20.0f,
            Time = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
        var addedMeasurement = _measurementsRepo.AddMeasurement(measurement);
        //Act
        var retrievedMeasurement = _measurementsRepo.GetMeasurementById(addedMeasurement.Id);
        //Assert
        Assert.NotNull(retrievedMeasurement);
        Assert.Equal(addedMeasurement.Id, retrievedMeasurement?.Id);
    }
}
