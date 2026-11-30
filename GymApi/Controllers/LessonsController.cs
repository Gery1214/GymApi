using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson(AddNewLessonDTO newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Name = newLessonDto.Name,
                    Trainer = newLessonDto.Trainer,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                };

                if (lesson != null)
                {
                    await _context.Lessons.AddAsync(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(201, lesson);
                }

                return StatusCode(404, lesson);
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons == null || lessons.Count == 0)
                {
                    return StatusCode(404, new { message = "Nincs még felvitt óra az adatbázisban." });
                }

                return StatusCode(200, lessons);
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Ilyen azonosítóval nem található óra." });
                }

                return StatusCode(200, lesson);
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, UpdateLessonDTO updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Ilyen azonosítóval nincs óra." });
                }

                lesson.Name = updateLessonDto.Name;
                lesson.Trainer = updateLessonDto.Trainer;
                lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                lesson.Level = updateLessonDto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, lesson);
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Ilyen azonosítóval nincs óra" });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres törlés!" });
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }
        }

    }
}

