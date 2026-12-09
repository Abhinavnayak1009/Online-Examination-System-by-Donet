using Microsoft.EntityFrameworkCore;

namespace ExamPreprationSystem.Models
{
    public class DatabaseList
    {
        public List<Student> Students { get; set; }
        public List<Teacher> Teachers { get; set; }
    }
}
