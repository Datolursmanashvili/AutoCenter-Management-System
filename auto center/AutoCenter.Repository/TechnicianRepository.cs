using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;
public class TechnicianRepository : RepositoryBase<Technician>, ITechnicianRepository
{
    public TechnicianRepository(MyDbContext context) : base(context)
    {
    }
}
