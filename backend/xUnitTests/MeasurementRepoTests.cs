using Microsoft.EntityFrameworkCore;
using restApi;
using restApi.Services;

namespace xUnitTests;

public class MeasurementRepoTests
{
    private IMeasurementsRepo _measurementsRepo;

    public MeasurementRepoTests()
    {
        var optionsBuilder = new DbContextOptionsBuilder<MeasurementsDbContext>();
        // https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
        optionsBuilder.UseSqlServer(Secrets.ConnectionString);

        MeasurementsDbContext _dbContext = new(optionsBuilder.Options);
        _measurementsRepo = new MeasurementsRepoDbEfCore(_dbContext);
    }

    [Fact]
    public void GetAllMeasurements()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements();
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }
    [Fact]
    public void GetAllMeasurements_Last24Hours_sortByTemperature()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds(), sortBy: "temperature");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Temperature, result.Last().Temperature);
        Assert.True(result.First().Temperature < result.Last().Temperature);
    }
    [Fact]
    public void GetAllMeasurements_Last24Hours_sortByHumidity()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds(), sortBy: "humidity");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Humidity, result.Last().Humidity);
        Assert.True(result.First().Humidity < result.Last().Humidity);
    }
    [Fact]
    public void GetAllMeasurements_SortByTime()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(sortBy: "time");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Time, result.Last().Time);
        Assert.True(result.First().Time < result.Last().Time);
    }
    [Fact]
    public void GetAllMeasurements_SortByTempDesc()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(sortBy: "timedesc");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Temperature, result.Last().Temperature);
        Assert.True(result.First().Temperature > result.Last().Temperature);
    }
    [Fact]
    public void GetAllMeasurements_SortByHumidityDesc()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(sortBy: "humiditydesc");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Humidity, result.Last().Humidity);
        Assert.True(result.First().Humidity > result.Last().Humidity);
    }
    [Fact]
    public void GetAllMeasurements_sortByTemperatureDesc()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(sortBy: "temperaturedesc");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.NotEqual(result.First().Temperature, result.Last().Temperature);
        Assert.True(result.First().Temperature > result.Last().Temperature);
    }
    [Fact]
    public void GetAllMeasurements_timespanDay()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds(), timespan: "day");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.All(m => m.Time >= DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds()));
    }
    [Fact]
    public void GetAllMeasurements_timespanWeek()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddDays(-7).ToUnixTimeSeconds(), timespan: "week");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.All(m => m.Time >= DateTimeOffset.UtcNow.AddDays(-7).ToUnixTimeSeconds()));
    }
    [Fact]
    public void GetAllMeasurements_timespanMonth()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddMonths(-1).ToUnixTimeSeconds(), timespan: "month");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.All(m => m.Time >= DateTimeOffset.UtcNow.AddMonths(-1).ToUnixTimeSeconds()));
    }
    [Fact]
    public void GetAllMeasurements_timespanYear()
    {
        //Act
        var result = _measurementsRepo.GetAllMeasurements(startTime: (int)DateTimeOffset.UtcNow.AddYears(-1).ToUnixTimeSeconds(), timespan: "year");
        //Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.All(m => m.Time >= DateTimeOffset.UtcNow.AddYears(-1).ToUnixTimeSeconds()));
    }
}

