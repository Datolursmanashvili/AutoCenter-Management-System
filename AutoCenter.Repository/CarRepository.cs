using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;

public class CarRepository : RepositoryBase<Car>, ICarRepository
{
    public CarRepository(MyDbContext context) : base(context)
    {
    }
}