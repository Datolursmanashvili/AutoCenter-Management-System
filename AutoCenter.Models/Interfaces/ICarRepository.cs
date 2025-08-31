namespace AutoCenter.Models.Interfaces;

public interface ICarRepository : IRepositoryBase<Car>
{
    Car CreateCar(string brand, string carModel, string color, string governmentNumber, double oneDayRentPrice, int id) =>
        new() { Brand = brand, Color = color, GovernmentNumber = governmentNumber, OneDayRentPrice = oneDayRentPrice, Id = id };
}
