using AutoCenter.Models.Interfaces;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;

namespace AutoCenter.Repository;

//Todo: დაამატეთ ტრანზაქციების ფუნქციონალი!

public class UnitOfWork :IUnitOfWork, IDisposable
{
    private readonly MyDbContext _context;
    private Lazy<IAdministratorRepository> _administratorRepository;
    private Lazy<ICarClassRepository> _carClassRepository;
    private Lazy<ICarRepository> _carRepository;
    private Lazy<IDriverRepository> _driverRepository;
    private Lazy<IClientRepository> _clientRepository;
    private Lazy<IEmployeeRepository> _employeeRepository;
    private Lazy<IOrderRepository> _orderRepository;
    private Lazy<ITechnicianRepository> _technicianRepository;

    public UnitOfWork()
    {
        _context = new();
        _administratorRepository = new Lazy<IAdministratorRepository>(() => new AdministratorRepository(_context));
        _carClassRepository = new Lazy<ICarClassRepository>(() => new CarClassRepository(_context));
        _carRepository = new Lazy<ICarRepository>(() => new CarRepository(_context));
        _driverRepository = new Lazy<IDriverRepository>(() => new DriverRepository(_context));
        _clientRepository = new Lazy<IClientRepository>(() => new ClientRepository(_context));
        _employeeRepository = new Lazy<IEmployeeRepository>(() => new EmployeeRepository(_context));
        _orderRepository = new Lazy<IOrderRepository>(() => new OrderRepository(_context));
        _technicianRepository = new Lazy<ITechnicianRepository>(() => new TechnicianRepository(_context));
    }

    
    public IAdministratorRepository AdministratorRepository => _administratorRepository.Value;
    public ICarClassRepository CarClassRepository => _carClassRepository.Value;
    public ICarRepository CarRepository => _carRepository.Value;
    public IDriverRepository DriverRepository => _driverRepository.Value;
    public IClientRepository ClientRepository => _clientRepository.Value;
    public IEmployeeRepository EmployeeRepository => _employeeRepository.Value;
    public IOrderRepository OrderRepository => _orderRepository.Value;
    public ITechnicianRepository TechnicianRepository => _technicianRepository.Value;

    public void Commit() => _context.SaveChanges();
    
    public void Dispose() => _context.Dispose();
}