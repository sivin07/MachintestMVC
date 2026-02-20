using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TEST.Service;
using TEST.ViewModel;

namespace TEST.Controllers
{
    public class InvigilatorController : Controller
    {
        private readonly IInvigilatorService _invigilatorService;

        // Constructor Injection
        public InvigilatorController(IInvigilatorService invigilatorService)
        {
            _invigilatorService = invigilatorService;
        }

        // GET: Invigilator
        public IActionResult Index()
        {
            var students = _invigilatorService.GetActiveStudentsBasic();
            return View(students);
        }


        public JsonResult GetStudentMarks(int id)
        {
            var marks = _invigilatorService.GetStudentMarksByStudentId(id);
            return Json(marks);
        }


        // GET: InvigilatorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: InvigilatorController/Create
        public ActionResult Create()
        {
            return View();
        }



        public JsonResult GetMarksForEdit(int id)
        {
            var data = _invigilatorService.GetMarksForEdit(id);
            return Json(data);
        }

        [HttpPost]
        public IActionResult UpdateStudentMarks(StudentEditViewModel model)
        {
            _invigilatorService.UpdateStudentMarks(model);
            return RedirectToAction("Index");
        }

        // POST: InvigilatorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InvigilatorController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InvigilatorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InvigilatorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InvigilatorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
