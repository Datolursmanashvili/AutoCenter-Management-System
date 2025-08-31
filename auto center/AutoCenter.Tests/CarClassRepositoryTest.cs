using AutoCenter.Models;
using AutoCenter.Repository;
using Xunit;
using AutoCenter.Tests.AttributePriority;


namespace AutoCenter.Tests;


[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class CarClassRepositoryTest : UnitOfWork
{
    private CarClass carClass = new();

    [Theory, TestPriority(1)]
    [InlineData("dato", 1)]
    public void Add(string autoClass, int id)
    {
        CarClassRepository.Add(CarClassRepository.CreateCarClass(autoClass, id));
        Assert.NotNull(AdministratorRepository.GetAll().Where(administrator => administrator.Id == id));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(CarClassRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int id) => Assert.NotNull(CarClassRepository.Get(carClass => carClass.Id == id));

}
