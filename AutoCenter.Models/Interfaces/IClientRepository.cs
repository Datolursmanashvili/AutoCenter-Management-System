namespace AutoCenter.Models.Interfaces;

public interface IClientRepository : IRepositoryBase<Client>
{
    Client CreateClient(string name, string surName, ulong phone ,int id) =>
      new() { Name = name, Surname = surName, Phone = phone, Id = id };
}
