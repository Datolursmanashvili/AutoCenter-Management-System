using System.Collections;

namespace AutoCenter.Models.Interfaces;

public interface IAdministratorRepository : IRepositoryBase<Administrator>
{
    Administrator CreateAdministrator(string name, string surname, ulong phone, string position, string education, int id) =>
       new() { Name = name, Surname = surname, Phone = phone, Position = position, Education = education , Id = id};
}
