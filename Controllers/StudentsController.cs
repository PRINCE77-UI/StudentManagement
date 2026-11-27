using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    /// <summary>
    /// CRUD endpoints for student records: /api/students
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class StudentsController(IStudentService service) : ControllerBase
    {
        // GET: api/students?search=aarav
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<Student>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<Student>> GetStudents([FromQuery] string? search)
        {
            return Ok(service.GetAll(search));
        }

        // GET: api/students/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = service.GetById(id);
            return student is null ? NotFoundProblem(id) : Ok(student);
        }

        // POST: api/students
        [HttpPost]
        [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public ActionResult<Student> AddStudent(StudentRequest request)
        {
            if (service.EmailExists(request.Email))
                return EmailConflictProblem();

            var created = service.Add(request);
            return CreatedAtAction(nameof(GetStudent), new { id = created.Id }, created);
        }

        // PUT: api/students/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public ActionResult<Student> UpdateStudent(int id, StudentRequest request)
        {
            if (service.GetById(id) is null)
                return NotFoundProblem(id);

            if (service.EmailExists(request.Email, ignoreId: id))
                return EmailConflictProblem();

            return Ok(service.Update(id, request));
        }

        // DELETE: api/students/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult DeleteStudent(int id)
        {
            return service.Delete(id) ? NoContent() : NotFoundProblem(id);
        }

        private ObjectResult NotFoundProblem(int id) =>
            Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Student not found",
                detail: $"No student exists with id {id}.");

        private ObjectResult EmailConflictProblem() =>
            Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Email already in use",
                detail: "Another student is already registered with this email address.");
    }
}
