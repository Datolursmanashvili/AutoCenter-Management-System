using AutoCenter.Models;
using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Microsoft.VisualBasic;
using Xunit;
namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class OrderRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData(2228, "2015, 12, 25", "2015, 12, 26",  1)]
    public void Add(double orderPrice, DateTime startOrder, DateTime endOrder, int id)
    {
        OrderRepository.Add(OrderRepository.CreateOrder( orderPrice,  startOrder,  endOrder, id));
        Assert.NotNull(OrderRepository.GetAll().Where(Order => Order.Id == id));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(OrderRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int id) => Assert.NotNull(OrderRepository.Get(Order => Order.Id == id));
}
