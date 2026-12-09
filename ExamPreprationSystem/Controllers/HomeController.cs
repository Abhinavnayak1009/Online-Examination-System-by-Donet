using ExamPreprationSystem.Filter;
using  ExamPreprationSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamPreprationSystem.Controllers
{
    [SessionFilter]
    public class HomeController : Controller
    {
        DbOperation db = new DbOperation();

        public IActionResult Index()
        {
            return View();
        }



        

        public IActionResult StudentHomePage()
        {
            ViewBag.StudentHomePage = true;
            return View();
        }

        public IActionResult TeacherHomePage()
        {
            return View();
        }

        public IActionResult AddQuestions()
        {
           
            return View();
        }

        [HttpPost]
        public IActionResult AddQuestions(Question e)
        {
            Console.WriteLine("we enter into Addquestion method");
            db.QuestionList.Add(e);
            db.SaveChanges();

            Console.WriteLine("we save teh question into list");
            return View();
        }


        public IActionResult QuestionShowTeacher()
        {
            return View(db.QuestionList.ToList());
        }


        public IActionResult QuestionPaper()
        {
            return View(db.QuestionList.ToList());

        }

        public IActionResult SubmitQuestionPaper(List<StudentAnswer> s)
        {
            foreach (StudentAnswer s2 in s)
            {
                db.AnswerList.Add(s2);
            }
            db.SaveChanges();
                
            return Redirect("/home/studentHomePage");
        }



        public IActionResult ResultPage()
        {
            var QuestionList = db.QuestionList.ToList();

            var AnswerList = db.AnswerList.ToList();

            ViewBag.AnswerList = AnswerList;

            return View(QuestionList);
        }
    }
}
