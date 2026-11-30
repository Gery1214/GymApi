namespace GymApi.Models.DTOs
{
    public class AddNewLessonDTO
    {
        public string? Name { get; set; }
        public string? Trainer { get; set; }
        public int? DurationMinutes { get; set; }
        public int? Level { get; set; }
    }
}
