namespace AutoCenter.Models.Interfaces;

public interface ITechnicianRepository : IRepositoryBase<Technician>
{
    Technician CreateTechnician(string name, string surName, ulong phone, string education, string experience, bool carResponsibility, int id) =>
    new() { Name = name, Surname = surName, Phone = phone, Education = education, Experience = experience, CarResponsibility = carResponsibility, Id = id };
}
