using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAllStudents());
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student student)
    {
        student.CreatedDate = DateTime.Now;
        await _service.AddStudent(student);
        return Ok("Student Added");
    }
    

[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, Student student)
{
    student.Id = id;
    await _service.UpdateStudent(student);
    return Ok("Student Updated");
}
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    await _service.DeleteStudent(id);
    return Ok("Student Deleted");
}

    
}