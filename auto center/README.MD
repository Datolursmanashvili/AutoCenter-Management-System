# AutoCenter Management System

A comprehensive automotive service center management application built with .NET using Repository Pattern, Unit of Work, and modern software engineering practices. This system manages all aspects of an auto service business including vehicles, employees, clients, and service orders.

## 📋 Project Overview

This desktop/web application provides complete workflow automation for automotive service centers, enabling efficient management of cars, employees, clients, service orders, and administrative operations.

## 🏗️ Architecture & Design Patterns

### **Repository Pattern + Unit of Work**
```
┌─────────────────────────────────────────────────────────────┐
│                    Presentation Layer                       │
│                  (Controllers/Forms)                        │
├─────────────────────────────────────────────────────────────┤
│                   Business Layer                            │
│                 (Service Classes)                           │
├─────────────────────────────────────────────────────────────┤
│                Repository Pattern Layer                     │
│              (Unit of Work + Repositories)                  │
├─────────────────────────────────────────────────────────────┤
│                    Data Access Layer                        │
│               (Entity Framework + Database)                 │
└─────────────────────────────────────────────────────────────┘
```

### **Unit of Work Pattern Implementation**
```csharp
public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly MyDbContext _context;
    
    // Lazy loading of repositories
    private Lazy<IAdministratorRepository> _administratorRepository;
    private Lazy<ICarRepository> _carRepository;
    private Lazy<IEmployeeRepository> _employeeRepository;
    // ... other repositories
    
    public void Commit() => _context.SaveChanges();  // Single transaction
    public void Dispose() => _context.Dispose();     // Resource cleanup
}
```

## 📁 Project Structure

### **🎯 AutoCenter.Models (Domain Models)**
```
Models/
├── Administrator.cs                 # System administrators
├── Car.cs                          # Vehicle information
├── CarClass.cs                     # Vehicle classifications
├── Client.cs                       # Customer management
├── Driver.cs                       # Driver information
├── Employee.cs                     # Staff management
├── Order.cs                        # Service orders
├── Technician.cs                   # Technical staff
└── Modelsdiagram.cd                # UML class diagram
```

### **🔧 AutoCenter.Repository (Data Access Layer)**
```
Repository/
├── AdministratorRepository.cs       # Admin data operations
├── CarClassRepository.cs           # Car class data operations
├── CarRepository.cs                # Vehicle data operations
├── ClientRepository.cs             # Client data operations
├── DriverRepository.cs             # Driver data operations
├── EmployeeRepository.cs           # Employee data operations
├── MyDbContext.cs                  # Entity Framework context
├── OrderRepository.cs              # Order data operations
├── RepositoryBase.cs               # Generic repository base
├── TechnicianRepository.cs         # Technician data operations
└── UnitOfWork.cs                   # Unit of Work implementation
```

### **🧪 AutoCenter.Tests (Testing Suite)**
```
Tests/
├── Attributes/                     # Custom test attributes
│   └── TestPriorityAttribute.cs    # Test execution priority
├── AdministratorRepositoryTest.cs  # Administrator repository tests
├── CarClassRepositoryTest.cs       # Car class repository tests
├── CarRepositoryTest.cs            # Car repository tests
├── ClientRepositoryTest.cs         # Client repository tests
├── DriverRepositoryTest.cs         # Driver repository tests
├── EmployeeRepositoryTest.cs       # Employee repository tests
├── OrderRepositoryTest.cs          # Order repository tests
├── RepositoryTestBase.cs           # Base test class
└── TechnicianRepositoryTest.cs     # Technician repository tests
```

### **🔌 Interfaces (Abstraction Layer)**
```
Interfaces/
├── IAdministratorRepository.cs     # Administrator repository interface
├── ICarClassRepository.cs          # Car class repository interface
├── ICarRepository.cs               # Car repository interface
├── IClientRepository.cs            # Client repository interface
├── IDriverRepository.cs            # Driver repository interface
├── IEmployeeRepository.cs          # Employee repository interface
├── IOrderRepository.cs             # Order repository interface
├── IRepositoryBase.cs              # Generic repository interface
└── ITechnicianRepository.cs        # Technician repository interface
```

## 🛠️ Technology Stack

- **Framework**: .NET 6.0+ 
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **Architecture**: Repository Pattern + Unit of Work
- **Testing**: MSTest/NUnit with comprehensive coverage
- **Design Patterns**: Repository, Unit of Work, Dependency Injection
- **Language Features**: Lazy Loading, Generic Repositories

## 🚗 Business Domain

### **Core Entities:**

#### **Car Management**
```csharp
public class Car 
{
    public int Id { get; set; }              // Vehicle ID
    public string Make { get; set; }         // Manufacturer (Toyota, BMW, etc.)
    public string Model { get; set; }        // Model name
    public string VIN { get; set; }          // Vehicle Identification Number
    public string LicensePlate { get; set; } // License plate number
    public int Year { get; set; }            // Manufacturing year
    public int CarClassId { get; set; }      // Foreign key to CarClass
    public CarClass CarClass { get; set; }   // Navigation property
}
```

#### **CarClass (Vehicle Categories)**
```csharp
public class CarClass 
{
    public int Id { get; set; }              // Class ID
    public string Name { get; set; }         // Class name (Sedan, SUV, Truck)
    public string Description { get; set; }  // Detailed description
    public decimal ServiceRate { get; set; } // Service pricing rate
}
```

#### **Employee Hierarchy**
```csharp
// Base employee class
public class Employee 
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PersonalNumber { get; set; }
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
}

// Specialized roles
public class Administrator : Employee  // System administrators
public class Technician : Employee   // Service technicians  
public class Driver : Employee       // Company drivers
```

#### **Client Management**
```csharp
public class Client 
{
    public int Id { get; set; }              // Client ID
    public string FirstName { get; set; }    // First name
    public string LastName { get; set; }     // Last name
    public string PhoneNumber { get; set; }  // Contact number
    public string Email { get; set; }        // Email address
    public string Address { get; set; }      // Physical address
    public List<Order> Orders { get; set; }  // Service history
}
```

#### **Service Orders**
```csharp
public class Order 
{
    public int Id { get; set; }              // Order ID
    public int ClientId { get; set; }        // Customer reference
    public int CarId { get; set; }           // Vehicle reference
    public int TechnicianId { get; set; }    // Assigned technician
    public DateTime OrderDate { get; set; }  // Service date
    public string ServiceDescription { get; set; } // Work description
    public decimal TotalCost { get; set; }    // Service cost
    public OrderStatus Status { get; set; }  // Order status
    
    // Navigation properties
    public Client Client { get; set; }
    public Car Car { get; set; }
    public Technician Technician { get; set; }
}
```

## 🔄 Unit of Work Pattern

### **Why Unit of Work?**
The Unit of Work pattern provides several benefits:
- **Transaction Management** - All changes saved in single transaction
- **Repository Coordination** - Multiple repositories work together
- **Resource Management** - Single context instance shared across repositories
- **Performance** - Batch operations and change tracking optimization

### **Implementation Details:**
```csharp
public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly MyDbContext _context;
    
    // Lazy initialization - repositories created only when needed
    private Lazy<IAdministratorRepository> _administratorRepository;
    private Lazy<ICarRepository> _carRepository;
    private Lazy<IClientRepository> _clientRepository;
    // ... other repositories
    
    public UnitOfWork()
    {
        _context = new MyDbContext();
        
        // Lazy repository initialization
        _administratorRepository = new Lazy<IAdministratorRepository>(
            () => new AdministratorRepository(_context));
        _carRepository = new Lazy<ICarRepository>(
            () => new CarRepository(_context));
        // ... initialize other repositories
    }
    
    // Property access triggers lazy loading
    public IAdministratorRepository AdministratorRepository => _administratorRepository.Value;
    public ICarRepository CarRepository => _carRepository.Value;
    // ... other repository properties
    
    // Single point for saving all changes
    public void Commit() => _context.SaveChanges();
    
    // Proper resource disposal
    public void Dispose() => _context.Dispose();
}
```

### **Usage Example:**
```csharp
// Business operation involving multiple repositories
public async Task ProcessServiceOrder(OrderDto orderDto)
{
    using var unitOfWork = new UnitOfWork();
    
    try
    {
        // 1. Get client information
        var client = await unitOfWork.ClientRepository.GetByIdAsync(orderDto.ClientId);
        
        // 2. Get car information
        var car = await unitOfWork.CarRepository.GetByIdAsync(orderDto.CarId);
        
        // 3. Assign technician
        var technician = await unitOfWork.TechnicianRepository
            .GetAvailableTechnicianAsync(orderDto.ServiceDate);
            
        // 4. Create service order
        var order = new Order {
            ClientId = client.Id,
            CarId = car.Id,
            TechnicianId = technician.Id,
            OrderDate = orderDto.ServiceDate,
            Status = OrderStatus.Scheduled
        };
        
        await unitOfWork.OrderRepository.AddAsync(order);
        
        // 5. Update technician availability
        technician.IsAvailable = false;
        await unitOfWork.TechnicianRepository.UpdateAsync(technician);
        
        // 6. Save all changes in single transaction
        unitOfWork.Commit();
    }
    catch (Exception ex)
    {
        // Transaction automatically rolled back
        throw new ServiceException("Failed to process order", ex);
    }
}
```

## 🧪 Comprehensive Testing Strategy

### **Repository Testing:**
```csharp
[TestClass]
public class CarRepositoryTest : RepositoryTestBase
{
    [TestMethod]
    [TestPriority(1)]
    public async Task AddCar_ShouldReturnSuccess_WhenValidData()
    {
        // Arrange
        var car = new Car {
            Make = "Toyota",
            Model = "Camry",
            VIN = "1HGBH41JXMN109186",
            Year = 2023
        };
        
        // Act
        var result = await _carRepository.AddAsync(car);
        
        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Id > 0);
    }
}
```

### **Test Priority System:**
```csharp
// Custom attribute for test execution order
[AttributeUsage(AttributeTargets.Method)]
public class TestPriorityAttribute : Attribute
{
    public int Priority { get; }
    public TestPriorityAttribute(int priority) => Priority = priority;
}
```

## 🔧 Installation & Setup

### **Prerequisites:**
- .NET 6.0 SDK or later
- SQL Server (LocalDB/Express/Full)
- Visual Studio 2022 or VS Code

### **Quick Start:**

1. **Clone Repository**
```bash
git clone <repository-url>
cd AutoCenter
```

2. **Configure Database**
Update connection string in configuration:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AutoCenterDb;Trusted_Connection=true;"
  }
}
```

3. **Apply Migrations**
```bash
dotnet ef database update
```

4. **Run Application**
```bash
dotnet run
```

5. **Run Tests**
```bash
dotnet test
```

## 📊 Business Workflows

### **Service Order Workflow:**
1. **Client Registration** → New customer added to system
2. **Vehicle Registration** → Car details and classification
3. **Service Booking** → Order creation with technician assignment
4. **Work Assignment** → Technician receives work order
5. **Service Completion** → Order status update and billing
6. **Payment Processing** → Financial transaction recording

### **Employee Management:**
- **Administrator** - System management and oversight
- **Technician** - Vehicle service and repair operations
- **Driver** - Vehicle transportation and delivery
- **Employee** - General staff management

### **Vehicle Management:**
- **Car Registration** - VIN, make, model, year tracking
- **Classification** - Vehicle type categorization
- **Service History** - Complete maintenance records
- **Client Association** - Vehicle ownership tracking

## 💼 Repository Pattern Implementation

### **Generic Base Repository:**
```csharp
public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    protected readonly MyDbContext _context;
    
    public RepositoryBase(MyDbContext context)
    {
        _context = context;
    }
    
    public virtual async Task<T> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }
    
    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }
    
    public virtual async Task<T> AddAsync(T entity)
    {
        _context.Set<T>().Add(entity);
        return entity;
    }
    
    public virtual async Task UpdateAsync(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }
    
    public virtual async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
            _context.Set<T>().Remove(entity);
    }
}
```

### **Specialized Repository Example:**
```csharp
public class CarRepository : RepositoryBase<Car>, ICarRepository
{
    public CarRepository(MyDbContext context) : base(context) { }
    
    // Specialized methods for Car entity
    public async Task<IEnumerable<Car>> GetCarsByMakeAsync(string make)
    {
        return await _context.Cars
            .Where(c => c.Make.ToLower() == make.ToLower())
            .Include(c => c.CarClass)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Car>> GetCarsByClassAsync(int carClassId)
    {
        return await _context.Cars
            .Where(c => c.CarClassId == carClassId)
            .Include(c => c.CarClass)
            .ToListAsync();
    }
    
    public async Task<Car> GetCarByVINAsync(string vin)
    {
        return await _context.Cars
            .Include(c => c.CarClass)
            .FirstOrDefaultAsync(c => c.VIN == vin);
    }
}
```

## 🎭 Domain Models Details

### **Employee Hierarchy:**
```csharp
// Base Employee class
public abstract class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PersonalNumber { get; set; }
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; }
}

// Specialized employee types
public class Administrator : Employee
{
    public string AdminLevel { get; set; }    // Admin permission level
    public List<string> Permissions { get; set; } // Specific permissions
}

public class Technician : Employee
{
    public string Specialization { get; set; } // Service specialization
    public int ExperienceYears { get; set; }   // Years of experience
    public List<string> Certifications { get; set; } // Professional certifications
    public bool IsAvailable { get; set; }      // Current availability
}

public class Driver : Employee
{
    public string LicenseNumber { get; set; }  // Driver's license
    public DateTime LicenseExpiry { get; set; } // License expiration
    public List<string> VehicleTypes { get; set; } // Authorized vehicle types
}
```

### **Service Order Management:**
```csharp
public class Order
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int CarId { get; set; }
    public int TechnicianId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string ServiceDescription { get; set; }
    public decimal EstimatedCost { get; set; }
    public decimal? ActualCost { get; set; }
    public OrderStatus Status { get; set; }
    public string Notes { get; set; }
    
    // Navigation properties
    public Client Client { get; set; }
    public Car Car { get; set; }
    public Technician Technician { get; set; }
}

public enum OrderStatus
{
    Scheduled,    // Order scheduled
    InProgress,   // Work in progress
    Completed,    // Service completed
    Cancelled,    // Order cancelled
    PendingParts, // Waiting for parts
    QualityCheck  // Quality inspection
}
```

## 💡 Design Pattern Benefits

### **Repository Pattern:**
- **Abstraction** - Decouples business logic from data access
- **Testability** - Easy to mock repositories for unit testing
- **Maintainability** - Centralized data access logic
- **Flexibility** - Easy to switch data sources

### **Unit of Work Pattern:**
- **Transaction Management** - Ensures data consistency
- **Performance** - Single context instance reduces overhead
- **Coordination** - Multiple repositories work together
- **Resource Management** - Proper disposal and cleanup

### **Lazy Loading:**
```csharp
// Repositories created only when accessed
private Lazy<ICarRepository> _carRepository;

// Property triggers creation if not exists
public ICarRepository CarRepository => _carRepository.Value;
```

**Benefits:**
- **Memory Efficiency** - Only used repositories are instantiated
- **Performance** - Faster application startup
- **Resource Optimization** - Minimal memory footprint

## 🧪 Testing Strategy

### **Test Organization:**
```csharp
[TestClass]
public class CarRepositoryTest : RepositoryTestBase
{
    [TestMethod]
    [TestPriority(1)]
    public async Task AddCar_ShouldCreateNewCar_WhenValidData()
    {
        // Arrange
        var car = CreateTestCar();
        
        // Act
        var result = await _unitOfWork.CarRepository.AddAsync(car);
        _unitOfWork.Commit();
        
        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Id > 0);
    }
    
    [TestMethod]
    [TestPriority(2)]
    public async Task GetCarByVIN_ShouldReturnCar_WhenVINExists()
    {
        // Test implementation
    }
}
```

### **Test Base Class:**
```csharp
public abstract class RepositoryTestBase
{
    protected UnitOfWork _unitOfWork;
    protected MyDbContext _context;
    
    [TestInitialize]
    public void Setup()
    {
        // Setup in-memory database for testing
        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _context = new MyDbContext(options);
        _unitOfWork = new UnitOfWork(_context);
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _unitOfWork?.Dispose();
        _context?.Dispose();
    }
}
```

## 🔧 Database Configuration

### **Entity Framework Context:**
```csharp
public class MyDbContext : DbContext
{
    public DbSet<Administrator> Administrators { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<CarClass> CarClasses { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Technician> Technicians { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure entity relationships
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Client)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.ClientId);
            
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Car)
            .WithMany()
            .HasForeignKey(o => o.CarId);
            
        modelBuilder.Entity<Car>()
            .HasOne(c => c.CarClass)
            .WithMany()
            .HasForeignKey(c => c.CarClassId);
            
        // Seed initial data
        modelBuilder.Entity<CarClass>().HasData(
            new CarClass { Id = 1, Name = "Sedan", ServiceRate = 50.00m },
            new CarClass { Id = 2, Name = "SUV", ServiceRate = 75.00m },
            new CarClass { Id = 3, Name = "Truck", ServiceRate = 100.00m }
        );
    }
}
```

## 📊 Business Operations

### **Service Order Processing:**
```csharp
public class OrderService
{
    private readonly UnitOfWork _unitOfWork;
    
    public async Task<Order> CreateServiceOrderAsync(CreateOrderDto dto)
    {
        // 1. Validate client exists
        var client = await _unitOfWork.ClientRepository.GetByIdAsync(dto.ClientId);
        if (client == null) throw new ArgumentException("Client not found");
        
        // 2. Validate car exists
        var car = await _unitOfWork.CarRepository.GetByIdAsync(dto.CarId);
        if (car == null) throw new ArgumentException("Car not found");
        
        // 3. Find available technician
        var technician = await _unitOfWork.TechnicianRepository
            .GetAvailableTechnicianAsync(dto.ServiceDate);
        if (technician == null) throw new InvalidOperationException("No available technician");
        
        // 4. Create order
        var order = new Order {
            ClientId = dto.ClientId,
            CarId = dto.CarId,
            TechnicianId = technician.Id,
            OrderDate = dto.ServiceDate,
            ServiceDescription = dto.Description,
            EstimatedCost = CalculateEstimatedCost(car.CarClass, dto.Services),
            Status = OrderStatus.Scheduled
        };
        
        // 5. Save all changes
        await _unitOfWork.OrderRepository.AddAsync(order);
        technician.IsAvailable = false;
        await _unitOfWork.TechnicianRepository.UpdateAsync(technician);
        
        _unitOfWork.Commit();
        
        return order;
    }
}
```

## 🔧 Development Commands

```bash
# Build project
dotnet build

# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Create migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Generate database script
dotnet ef script

# Publish application
dotnet publish -c Release
```

## 📈 Performance Optimizations

### **Lazy Loading Benefits:**
- Repositories instantiated only when needed
- Reduced memory consumption
- Faster application startup
- Better resource utilization

### **Entity Framework Optimizations:**
```csharp
// Include related data efficiently
public async Task<Car> GetCarWithDetailsAsync(int id)
{
    return await _context.Cars
        .Include(c => c.CarClass)
        .Include(c => c.Orders)
            .ThenInclude(o => o.Technician)
        .FirstOrDefaultAsync(c => c.Id == id);
}

// Projection for read-only scenarios
public async Task<IEnumerable<CarSummaryDto>> GetCarSummariesAsync()
{
    return await _context.Cars
        .Select(c => new CarSummaryDto {
            Id = c.Id,
            Make = c.Make,
            Model = c.Model,
            ClassName = c.CarClass.Name
        })
        .ToListAsync();
}
```

## 🚀 Deployment

### **Local Development:**
```bash
dotnet run --environment Development
```

### **Production Deployment:**
```bash
dotnet publish -c Release -o ./publish
dotnet ./publish/AutoCenter.dll --environment Production
```

### **Docker Support:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:6.0
COPY ./publish /app
WORKDIR /app
EXPOSE 80
ENTRYPOINT ["dotnet", "AutoCenter.dll"]
```

## 📞 Support & Troubleshooting

### **Common Issues:**

**1. Unit of Work Disposal:**
```csharp
// Always use using statement
using var unitOfWork = new UnitOfWork();
// Work with repositories
unitOfWork.Commit();
// Automatic disposal
```

**2. Repository Lazy Loading:**
- Repositories are created on first access
- Shared context across all repositories
- Single transaction boundary

**3. Entity Framework Tracking:**
- Changes tracked automatically
- Call `Commit()` to persist changes
- Use `AsNoTracking()` for read-only queries

## 🏷️ Project Information

- **Version**: 1.0
- **Status**: Production Ready
- **License**: MIT
- **Platform**: Cross-platform (.NET)
- **Database**: SQL Server + Entity Framework Core
- **Architecture**: Repository Pattern + Unit of Work
- **Domain**: Automotive Service Management

---

**Built with modern .NET practices focusing on maintainability, testability, and performance**