using AutoCenter.Models;
using AutoCenter.Models.Interfaces;

namespace AutoCenter.Repository;

public class ClientRepository : RepositoryBase<Client>, IClientRepository
{
    public ClientRepository(MyDbContext context) : base(context)
    {
    }

}

