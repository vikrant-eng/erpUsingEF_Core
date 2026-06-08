
using Microsoft.EntityFrameworkCore;
public class EmpRepository : IEmpRepository
{
    private readonly AppDbContext _context;

    public EmpRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Emp> GetEmpByIdAsync(Guid id)
    {
        return await _context.Emps.FindAsync(id);
    }

    public async Task<List<Emp>> GetAllEmpsAsync()
    {
        return await _context.Emps.ToListAsync();
    }

    public async Task<Emp> AddAsync(Emp emp)
    {
        _context.Emps.Add(emp);
        await _context.SaveChangesAsync();
        return emp;
    }

    public async Task<bool> UpdateEmpAsync(Emp emp)
    {
        var existingEmp = await _context.Emps.FindAsync(emp.Id);
        if (existingEmp == null) return false;

        existingEmp.name = emp.name;
        existingEmp.email = emp.email;
        existingEmp.phone = emp.phone;
        existingEmp.address = emp.address;
        existingEmp.position = emp.position;
        existingEmp.salary = emp.salary;
        existingEmp.Department = emp.Department;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEmpAsync(Guid id)
    {
        var emp = await _context.Emps.FindAsync(id);
        if (emp == null) return false;

        _context.Emps.Remove(emp);
        await _context.SaveChangesAsync();
        return true;
    }
}