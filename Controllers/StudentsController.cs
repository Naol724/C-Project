using Microsoft.AspNetCore.Mvc;
using HULibraryMvc.Models;
using HULibraryMvc.Services;

namespace HULibraryMvc.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentStore _store;

        public StudentsController(StudentStore store) => _store = store;

        // GET: /Students
        public IActionResult Index(string? search)
        {
            ViewBag.Search = search;
            var students = _store.Search(search ?? "");
            return View(students);
        }

        // GET: /Students/Create
        public IActionResult Create() => View();

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (_store.StudentIdExists(student.StudentId))
                ModelState.AddModelError("StudentId", "This Student ID is already registered.");

            if (!ModelState.IsValid) return View(student);

            _store.Add(student);
            TempData["Success"] = $"Student \"{student.FullName}\" registered successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Edit/5
        public IActionResult Edit(int id)
        {
            var student = _store.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (_store.StudentIdExists(student.StudentId, student.Id))
                ModelState.AddModelError("StudentId", "This Student ID is already used by another student.");

            if (!ModelState.IsValid) return View(student);

            if (!_store.Update(student)) return NotFound();

            TempData["Success"] = $"Student \"{student.FullName}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Delete/5
        public IActionResult Delete(int id)
        {
            var student = _store.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _store.GetById(id);
            var name = student?.FullName ?? "Student";
            _store.Delete(id);
            TempData["Success"] = $"\"{name}\" has been deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
