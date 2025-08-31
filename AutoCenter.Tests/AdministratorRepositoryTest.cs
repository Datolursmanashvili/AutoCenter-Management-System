using AutoCenter.Models;
using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Xunit;

namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class AdministratorRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData("dato", "lursmanashvili", "548474", "admin", "dawdaw", 1)]
    public void Add(string name, string surname, string phone, string position, string education, int Id = 1)
    {
        AdministratorRepository.Add(AdministratorRepository.CreateAdministrator(name, surname, phone, position, education, Id));
        Assert.NotNull(AdministratorRepository.GetAll().Where(administrator => administrator.Id == 1));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(AdministratorRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int Id) => Assert.NotNull(AdministratorRepository.Get(administrator => administrator.Id == Id));

}


