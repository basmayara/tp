using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Filters;
using WebApplication3.Mappers;
using WebApplication3.Models;
using WebApplication3.services;
using WebApplication3.ViewModels;

namespace WebApplication3.Controllers
{
    [AuthFiltre]
    [ThemeFilter]
    [JournalisationFilter]
    public class TodoController : Controller
    {
        private readonly ISessionManagerService session;

        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }

        // INDEX
        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);

            ViewBag.count = list.Count;
            ViewBag.theme = HttpContext.Items["theme"];

            return View(list);
        }

        // ADD GET
        public IActionResult Add()
        {
            return View();
        }

        // ADD POST
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            list.Add(TodoMapper.GetTodoFromTodoAddVM(vm));

            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoEditVM vm = TodoMapper.GetTodoEditVMFromTodo(todo);
            return View(vm);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(TodoEditVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            Todo todo = list.FirstOrDefault(t => t.Id == vm.Id);

            if (todo == null)
            {
                TempData["Error"] = "TODO introuvable";
                return RedirectToAction(nameof(Index));
            }

            TodoMapper.UpdateTodoFromEditVM(todo, vm);
            session.Add("todos", list, HttpContext);

            TempData["Success"] = "TODO modifié avec succès";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);

            Todo todo = list.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return Json(new { success = false, message = "TODO introuvable" });

            list.Remove(todo);
            session.Add("todos", list, HttpContext);

            return Json(new { success = true, message = "TODO supprimé avec succès" });
        }

    }
}
