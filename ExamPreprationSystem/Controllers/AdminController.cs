using ExamPreprationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamPreprationSystem.Controllers
{
    public class AdminController : Controller
    {
        DbOperation db = new DbOperation();

        public IActionResult DatabaseInfo()
        {
            var viewModel = new DatabaseList
            {
                Students = db.StudentList.ToList(),
                Teachers = db.TeacherList.ToList()
            };

            return View(viewModel);
        }


        public IActionResult Delete( Admin admin)
        {
            db.AdminList.Remove(admin);
            db.SaveChanges();

            return Redirect("/admin/databaseinfo");
        }


        [HttpPost]
        public IActionResult StudentDelete( int Id)
        {
            Student student = db.StudentList.Find(Id);
            db.StudentList.Remove(student);
            db.SaveChanges();
            return Redirect("/admin/databaseinfo");
        }
              
        
        public IActionResult TeacherDelete(int Id)
        {
            Teacher teacher = db.TeacherList.Find(Id);
            db.TeacherList.Remove(teacher);
            db.SaveChanges();

            return Redirect("/admin/databaseinfo");
        }

    }
}
