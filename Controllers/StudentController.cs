using Frontend.Models;
using Frontend.Service;
using Microsoft.AspNetCore.Mvc;

namespace Frontend.Controllers
{
    public class StudentController : Controller
    { 
        private readonly ApiService _api;

        public StudentController()
        {
            _api = new ApiService();
        }

        public async Task<IActionResult> Index()
        {
            var students = await _api.GetAll();
            ViewBag.ApiBase = _api.ApiHost;

            return View(students);
        }

        public async Task<IActionResult> Edit(int ID)
        {
            var student = await _api.GetById(ID);
            if (student == null) return View("Error");
            ViewBag.ApiBase = _api.ApiHost;
            return View(student);
        }
        
        [HttpPost]
        public async Task<IActionResult> Edit(int ID, Student s, string editPassword)
        {
            var existing = await _api.GetById(ID);
            if (existing == null) return View("Error");
            ViewBag.ApiBase = _api.ApiHost;

            if (string.IsNullOrEmpty(editPassword) || editPassword != "12345")
            {
                ModelState.AddModelError(string.Empty, "Incorrect password. Edit not allowed.");

                return View(existing);
            }
            existing.Name = s.Name;
            existing.Age = s.Age;
            existing.DateOfBirth = s.DateOfBirth;
            existing.Address = s.Address;
            existing.State = s.State;
            existing.PhoneNumber = s.PhoneNumber;
            existing.Subjects = s.Subjects;

            existing.PhotoFile = s.PhotoFile;

            var result = await _api.Update(ID, existing);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student s)
        {
            if (!ModelState.IsValid)
            {
                return View(s);
            }

            var result = await _api.Create(s);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int ID)
        {
            var student = await _api.GetById(ID);
            if (student == null) return View("Error");

            await _api.Delete(ID);
            return RedirectToAction("Index");
        }
    }
}
