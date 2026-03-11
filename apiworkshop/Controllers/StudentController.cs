using Microsoft.AspNetCore.Mvc;

namespace apiworkshop.Controllers;

[ApiController]
[Route("Student")]
public class StudentController : ControllerBase
{
    private readonly ILogger<StudentController> _logger;

    // list of students
    private static List<Student> students = new List<Student>
    {
        new Student { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", Age = 21, Major = "Computer Science" },
        new Student { Id = 2, FirstName = "Sara", LastName = "Smith", Email = "sara@example.com", Age = 22, Major = "Information Technology" },
        new Student { Id = 3, FirstName = "Mike", LastName = "Brown", Email = "mike@example.com", Age = 20, Major = "Software Engineering" }
    };

    public StudentController(ILogger<StudentController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IEnumerable<Student> GetStudents()
    {
        return students;
    }

    [HttpPost]
    public ActionResult<Student> CreateStudent(Student student)
    {
        student.Id = students.Count + 1;
        students.Add(student);

        return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student);
    }


    [HttpGet("{id}")]
    public ActionResult<Student> GetStudentById(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }


    [HttpPut("{id}")]
    public ActionResult<Student> UpdateStudent(int id, Student updatedStudent)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        student.FirstName = updatedStudent.FirstName;
        student.LastName = updatedStudent.LastName;
        student.Email = updatedStudent.Email;
        student.Age = updatedStudent.Age;
        student.Major = updatedStudent.Major;

        return Ok(student);
    }

/* This is a sample Student record for PUT, copy it to the BODY of postman

{
    "id": 4,
    "firstName": "Jane M ",
    "lastName": "Smith",
    "email": "smith.1234@osu.edu",
    "age": 21,
    "major": "ACCTMIS"
}

*/

    [HttpDelete("{id}")]
    public IActionResult DeleteStudent(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        students.Remove(student);

        return NoContent();
    }






}