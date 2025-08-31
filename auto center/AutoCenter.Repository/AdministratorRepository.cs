using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;

public class AdministratorRepository : RepositoryBase<Administrator>, IAdministratorRepository
{
    public AdministratorRepository(MyDbContext context) : base(context)
    {
    }
   
}
