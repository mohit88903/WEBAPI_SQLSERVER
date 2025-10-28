using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherDetailsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeacherDetailsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeacherDetail>>> GetTeacherDetails()
        {
            return await _context.TeacherDetails.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherDetail>> GetTeacherDetail(int id)
        {
            var teacherDetail = await _context.TeacherDetails.FindAsync(id);

            if (teacherDetail == null)
            {
                return NotFound();
            }

            return teacherDetail;
        }

        [HttpPost]
        public async Task<ActionResult<TeacherDetail>> PostTeacherDetail(TeacherDetail teacherDetail)
        {
            _context.TeacherDetails.Add(teacherDetail);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTeacherDetail), new { id = teacherDetail.Id }, teacherDetail);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTeacherDetail(int id, TeacherDetail teacherDetail)
        {
            if (id != teacherDetail.Id)
            {
                return BadRequest();
            }

            _context.Entry(teacherDetail).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacherDetail(int id)
        {
            var teacherDetail = await _context.TeacherDetails.FindAsync(id);
            if (teacherDetail == null)
            {
                return NotFound();
            }

            _context.TeacherDetails.Remove(teacherDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
