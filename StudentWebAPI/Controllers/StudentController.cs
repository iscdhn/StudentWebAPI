using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentWebAPI.Data;

namespace StudentWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApidemoContext context;

        public StudentController(ApidemoContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> Get()
        {
            var students = await context.Students.ToListAsync();
            return students;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> Get(int id)
        {
            var student = await context.Students.FirstOrDefaultAsync(item => item.Roll==id);
            if(student!=null)
            {
                return student;
            }
            return NotFound();
        }
        [HttpPost]
        public async Task<ActionResult> Post(Student student)
        {
            if(student!=null)
            {
                await context.Students.AddAsync(student);
                try
                {
                    await context.SaveChangesAsync();
                }
                catch(Exception ex)
                {
                    return NotFound();
                }
                return Ok();
            }
            return NotFound();
        }
        [HttpPut]
        public async Task<ActionResult> Put(int id,Student student)
        {
            if(id==student.Roll)
            {
                context.Students.Update(student);
                await context.SaveChangesAsync();
                return Ok();

            }
            return NotFound();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            if(id!=null)
            {
                var student = await context.Students.FirstOrDefaultAsync(item => item.Roll == id);
                if(student!=null)
                {
                    context.Students.Remove(student);
                    await context.SaveChangesAsync();
                    return Ok();
                }
            }
            return NotFound();
        }
    }
}
