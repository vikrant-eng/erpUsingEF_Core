
public interface IEmpRepository
{
    Task<Emp> GetEmpByIdAsync(Guid id);
    Task<List<Emp>> GetAllEmpsAsync();
    Task<Emp> AddAsync(Emp  emp);  
    Task <bool> UpdateEmpAsync(Emp emp);
    Task <bool> DeleteEmpAsync(Guid id);

}