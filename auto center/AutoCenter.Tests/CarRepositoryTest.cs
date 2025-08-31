using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Xunit;
namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class CarRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData("bmw", "328F30M", "blue", "boss", 1000, 1)]
    public void Add(string brand, string carModel, string color, string governmentNumber, double oneDayRentPrice, int id)
    {
        CarRepository.Add(CarRepository.CreateCar(brand, carModel, color, governmentNumber, oneDayRentPrice, id));
        Assert.NotNull(CarRepository.GetAll().Where(car => car.Id == id));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(CarRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int id) => Assert.NotNull(CarRepository.Get(car => car.Id == id));
}
