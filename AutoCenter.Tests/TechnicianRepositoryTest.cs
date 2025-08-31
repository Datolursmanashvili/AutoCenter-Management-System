using AutoCenter.Models;
using AutoCenter.Repository;
using AutoCenter.Tests.AttributePriority;
using Xunit;

namespace AutoCenter.Tests;

[CollectionDefinition("SequentialRepositoriesTests", DisableParallelization = true)]
[TestCaseOrderer("AutoCenter.Tests.PriorityOrderer", "AutoCenter.Tests")]
public class TechnicianRepositoryTest : UnitOfWork
{
    [Theory, TestPriority(1)]
    [InlineData("dato", "lursmanashvili", 548474, "admin", "2", false, 1)]
    public void Add(string name, string surName, ulong phone, string education, string experience, bool carResponsibility, int id)
    {
        TechnicianRepository.Add(TechnicianRepository.CreateTechnician(name, surName, phone, education, experience, carResponsibility, id));
        Assert.NotNull(TechnicianRepository.GetAll().Where(Technician => Technician.Id == 1));
    }

    [Fact]
    public void Load() => Assert.NotEmpty(TechnicianRepository.GetAll());

    [Theory, TestPriority(2)]
    [InlineData(1)]
    public void Get(int Id) => Assert.NotNull(TechnicianRepository.Get(Technician => Technician.Id == Id));
}
