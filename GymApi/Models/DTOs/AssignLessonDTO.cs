namespace GymApi.Models.DTOs
{
    public class AssignLessonDTO
    {
        public Guid MemberId { get; set; }
        public Guid LessonId { get; set; }
    }
}
