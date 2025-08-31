using AutoCenter.Models;
using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Xunit;
namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]

public class DriverRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData("bmw", "328F30M", 2185, 25152,"1000" , 1)]
    public void Add(string name, string surName, ulong phone, ulong licenseNumber, string licenseCategory, int id)
    {
        DriverRepository.Add(DriverRepository.CreateDriver( name,  surName,  phone,  licenseNumber,  licenseCategory, id));
        Assert.NotNull(DriverRepository.GetAll().Where(Driver => Driver.Id == id));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(DriverRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int id) => Assert.NotNull(DriverRepository.Get(Driver => Driver.Id == id));
}
