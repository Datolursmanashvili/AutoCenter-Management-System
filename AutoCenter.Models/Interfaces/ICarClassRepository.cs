namespace AutoCenter.Models.Interfaces;

public interface ICarClassRepository : IRepositoryBase<CarClass>
{
    CarClass CreateCarClass(string autoClass, int id) =>
      new() {AutoClass = autoClass, Id = id };
}
