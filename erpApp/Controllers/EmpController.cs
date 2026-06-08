using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmpController : ControllerBase
{
    private readonly IEmpRepository _repository;

    public EmpController(IEmpRepository repository)
    {
        _repository = repository;
    }

[HttpGet]
public async Task<IActionResult> GetAll()
{
    var employees = await _repository.GetAllEmpsAsync();

    return Ok(employees);
}
[HttpGet("{id}")]
public async Task<IActionResult> GetById(Guid id)
{
    var employee = await _repository.GetEmpByIdAsync(id);

    if (employee == null)
        return NotFound();

    return Ok(employee);
}
[HttpPost]
public async Task<IActionResult> Create([FromBody] Emp employee)
{
    employee.Id = Guid.NewGuid();
    var result = await _repository.AddAsync(employee);
    return Ok(result);
}
[HttpPut]
public async Task<IActionResult> Update([FromBody] Emp employee)
{
      if (employee.Id == Guid.Empty)
        return BadRequest("Invalid Id");
    var result = await _repository.UpdateEmpAsync(employee);

    if (!result)
        return NotFound();

    return Ok("Updated Successfully");
}
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(Guid id)
{
    var result = await _repository.DeleteEmpAsync(id);

    if (!result)
        return NotFound();

    return Ok("Deleted Successfully");
}
}