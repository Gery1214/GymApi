using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context; 

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }
        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDTO assignLessonDTO)
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == assignLessonDTO.MemberId);

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == assignLessonDTO.LessonId);

            if (member == null || lesson == null)
            {
                return NotFound("Nincs ilyen óra vagy tag");
            }

            member.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return Ok("Sikeresen feliratkoztál az órára");
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] AssignLessonDTO deleteLessonDTO)
        {

            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == deleteLessonDTO.MemberId);

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == deleteLessonDTO.LessonId);

            if (member == null || lesson == null)
            {
                return NotFound("Nincs ilyen óra vagy tag");
            }

            member.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            return Ok("Az összerendelés sikeresen törölve.");
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> GetAllMembersAllLessons()
        {
            var membersWithLessons = await _context.Members
                .Include(m => m.Lessons)
                .ToListAsync();

            return Ok(membersWithLessons);
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> GetMemberAndLessons([FromQuery] Guid id)
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
            {
                return NotFound("Ilyen azonosítóval nincs tag.");
            }

            return Ok(member.Lessons);
        }
    }
}
