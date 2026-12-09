using ExamPreprationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamPreprationSystem.Controllers
{
    public class DbOperation : DbContext
    {
        public virtual DbSet<Admin> AdminList { get; set; }
        public virtual DbSet<Question> QuestionList { get; set; }
        public virtual DbSet<StudentAnswer> AnswerList{ get; set; }
        public virtual DbSet<Teacher> TeacherList { get; set; }
        public virtual DbSet<Student> StudentList {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=ExamPreprationSystem;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False");
        }
    }
}
