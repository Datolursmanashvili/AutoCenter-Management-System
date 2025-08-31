using AutoCenter.Models;
using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Xunit;
namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class ClientRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData("bmw", "328F30M",  1000, 1)]
    public void Add(string name, string surName, ulong phone, int id)
    {
        ClientRepository.Add(ClientRepository.CreateClient(name,  surName,  phone,  id));
        Assert.NotNull(ClientRepository.GetAll().Where(car => car.Id == id));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(ClientRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int id) => Assert.NotNull(ClientRepository.Get(Client => Client.Id == id));
}
