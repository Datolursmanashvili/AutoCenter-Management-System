using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;

public class DriverRepository : RepositoryBase<Driver>, IDriverRepository
{
    public DriverRepository(MyDbContext context) : base(context)
    {
    }
}

