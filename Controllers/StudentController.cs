using Microsoft.AspNetCore.Mvc;
using mvc_pattern.Models;

namespace MyApp.Namespace
{
    public class StudentController : Controller
    {
        // GET: StudentController
        public IActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ContentResult EasterEgg()
        {
            return Content("You found an easter egg!");
        }

        public JsonResult GetValue()
        {
            var name = "Srijan Dahal";
            return Json(new {data = name});
        }

        public PartialViewResult PartialViewResult()
        {
            return PartialView("_PartialView");
        }

        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(StudentViewModel stu)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = stu.Name + " : Record Submitted Successfully";
            }
            return View();
        }

    }
}
