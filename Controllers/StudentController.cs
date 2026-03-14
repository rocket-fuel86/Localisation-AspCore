using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HW7.Repository;
using Microsoft.Extensions.Localization;

namespace HW7.Controllers
{
    public class StudentController : Controller
    {
        private readonly IRepository _repo;
        private readonly IStringLocalizer<StudentController> _localizer; // !!!

        public StudentController(IRepository repo, IStringLocalizer<StudentController> localizer) // !!!
        {
            _repo = repo;
            _localizer = localizer; // !!!
        }

        public async Task<IActionResult> Index()
        {
            var model = await _repo.GetStudentList();
            return View(model);
        }

        // GET: Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetStudent(id.Value);
            if (student == null)
                return NotFound(_localizer["StudentNotFound", id.Value]); // !!!

            return View(student);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Surname,Age,GPA")] Student student)
        {
            if (ModelState.IsValid)
            {
                await _repo.Create(student);
                await _repo.Save();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetStudent(id.Value);
            if (student == null)
                return NotFound(_localizer["StudentNotFound", id.Value]); // !!!

            return View(student);
        }

        // POST: Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Surname,Age,GPA")] Student student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _repo.Update(student);
                    await _repo.Save();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await StudentExists(student.Id))
                        return NotFound(_localizer["StudentNotFound", student.Id]); // !!!

                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _repo.GetStudent(id.Value);
            if (student == null)
                return NotFound(_localizer["StudentNotFound", id.Value]); // !!!

            return View(student);
        }

        // POST: Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _repo.GetStudent(id);
            if (student == null)
            {
                // cтудента вже немає — просто редіректимо (або можна показати повідомлення)
                return RedirectToAction(nameof(Index));
            }

            await _repo.Delete(id);
            await _repo.Save();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> StudentExists(int id)
        {
            var student = await _repo.GetStudent(id);
            return student != null;
        }
    }
}