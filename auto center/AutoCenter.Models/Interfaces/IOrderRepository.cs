namespace AutoCenter.Models.Interfaces;

public interface IOrderRepository : IRepositoryBase<Order>
{
    Order CreateOrder(double orderPrice, DateTime startOrder, DateTime endOrder, int id) =>
   new() { OrderPrice = orderPrice, StartOrder = startOrder, EndOrder = endOrder, Id = id };
}
