using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;

public class OrderRepository : RepositoryBase<Order>, IOrderRepository
{
    public OrderRepository(MyDbContext context) : base(context)
    {
    }
}

