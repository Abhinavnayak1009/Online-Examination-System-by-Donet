using ExamPreprationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace ExamPreprationSystem.Controllers
{
    public class LoginController : Controller
    {
        DbOperation db = new DbOperation();

        public IActionResult Login()
        {
            return View();
        }







        [HttpPost]
        public IActionResult Login(String Email, String Password, String Role)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(Email) ||
                    string.IsNullOrWhiteSpace(Password) ||
                    string.IsNullOrWhiteSpace(Role))
                {
                    TempData["Message"] = "All fields are required";
                    return Redirect("/Login/login");
                }

                if (Role.Equals("student", StringComparison.OrdinalIgnoreCase))
                {
                    Student student = db.StudentList
                        .FirstOrDefault(s => s.Email == Email);

                    if (student != null && student.Password == Password)
                    {
                        HttpContext.Session.SetString("Email", Email);
                        return Redirect("/Home/studenthomepage");
                    }
                }
                else if (Role.Equals("teacher", StringComparison.OrdinalIgnoreCase))
                {
                    Teacher teacher = db.TeacherList
                        .FirstOrDefault(s => s.Email == Email);

                    if (teacher != null && teacher.Password == Password)
                    {
                        HttpContext.Session.SetString("Email", Email);
                        return Redirect("/Home/teacherhomepage");
                    }
                }
                else if (Role.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    Admin admin = db.AdminList
                        .FirstOrDefault(s => s.Email == Email);

                    if (admin != null && admin.Password == Password)
                    {
                        HttpContext.Session.SetString("Email", Email);
                        return Redirect("/admin/databaseinfo");
                    }
                }


                else
                {
                    TempData["Message"] = "Invalid role";
                    return Redirect("/Login/login");
                }

                TempData["Message"] = "Invalid credentials";
                return Redirect("/Login/login");
            }

            return View();
        }



        //[HttpPost]
        //public IActionResult Login(String Email, String Password, String Role)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        if (Email == null || Password == null || Role == null)
        //        {
        //            return Redirect("/Login/login");
        //        }
        //        if (Role.Equals("student"))
        //        {
        //            Student student = db.StudentList
        //                .FirstOrDefault(s => s.Email == Email);

        //            if (student != null)
        //            {
        //                if (student.Password == Password)
        //                {
        //                    HttpContext.Session.SetString("Email", Email);
        //                    return Redirect("/home/studenthomepage");
        //                }

        //                else
        //                {
        //                    ViewBag.Message = "Invalid credentail please enter the right one";
        //                    return Redirect("/Login/login");
        //                }
        //            }
        //            else
        //            {
        //                return Redirect("/Login/login");
        //            }


        //        }
        //        else
        //        {
        //            Teacher teacher = db.TeacherList
        //               .FirstOrDefault(s => s.Email == Email);

        //            if (teacher != null)
        //            {
        //                if (teacher.Password == Password)
        //                {
        //                    HttpContext.Session.SetString("Email", Email);

        //                    return Redirect("/Home/teacherhomepage");
        //                }
        //                else
        //                    return Redirect("/Login/login");
        //            }
        //            else
        //            {
        //                return Redirect("/Login/login");
        //            }

        //        }
        //    }
        //    return View();
        //}








        public IActionResult StudentSignUp()
        {
            return View();

        }

        [HttpPost]
        public IActionResult StudentSignUp(Student s)
        {
            db.StudentList.Add(s);
            db.SaveChanges();

            return Redirect("/login/login");
        }
        public IActionResult AdminSignUp()
        {
            return View();
        }


        [HttpPost]

        public IActionResult AdminSignUp(Admin admin)
        {
            db.AdminList.Add(admin);
            db.SaveChanges();

            return Redirect("/login/login");
        }

        public IActionResult ChoiceForSignin(String? role)
        {
            if (string.IsNullOrEmpty(role)) return Redirect("/Login/login");

            if (role.Equals("student"))
                return Redirect("/Login/studentsignup");

            else if (role.Equals("teacher"))

                return Redirect("/Login/teachersignup");

            else
                return Redirect("/Login/Adminsignup");
        }
        public IActionResult TeacherSignUp()
        {
            return View();

        }

        [HttpPost]
        public IActionResult TeacherSignUp(Teacher s)
        {
            db.TeacherList.Add(s);
            db.SaveChanges();

            return Redirect("/login/login");
        }





      


        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("Email");
            return Redirect("/Login/Login");
        }

       
    }


}

