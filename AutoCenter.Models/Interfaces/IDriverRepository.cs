namespace AutoCenter.Models.Interfaces;

public interface IDriverRepository : IRepositoryBase <Driver>
{
    Driver CreateDriver(string name, string surName, ulong phone, ulong licenseNumber, string licenseCategory, int id) =>
       new() { Name = name, Surname = surName, Phone = phone,LicenseNumber = licenseNumber, LicenseCategory = licenseCategory, Id = id };
}
