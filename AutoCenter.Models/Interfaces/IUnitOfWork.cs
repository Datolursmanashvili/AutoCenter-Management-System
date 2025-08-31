namespace AutoCenter.Models.Interfaces;

public interface IUnitOfWork
{
    IAdministratorRepository AdministratorRepository { get; }
    ICarClassRepository CarClassRepository { get; }
    ICarRepository CarRepository { get; }
    IDriverRepository DriverRepository { get; }
    IClientRepository ClientRepository { get; }
    IEmployeeRepository EmployeeRepository { get; }
    IOrderRepository OrderRepository { get; }
    ITechnicianRepository TechnicianRepository { get; }
    void Commit();

}
