using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        private readonly TodoDbContext context;
        public TodoController(TodoDbContext todoDbContext)
        {
            context = todoDbContext;
        }

        public IActionResult Todos(string searchString, string category)
        {
            var todos = context.Todos
                   .AsNoTracking()
                   .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                todos = todos.Where(t =>
                    t.Title.Contains(searchString) ||
                    t.Description.Contains(searchString));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                todos = todos.Where(t => t.Category == category);
            }

            return View(todos.ToList());
        }

        [HttpGet]
        public IActionResult AddEditTodo(int? Id)
        {
            if (Id != null)
            {
                var todo = context.Todos.FirstOrDefault(t => t.Id == Id);
                return View(todo);
            }
            return View(new Todo());
        }

        [HttpPost]
        public IActionResult AddEditTodoSubmit(Todo todo)
        {
            if(!ModelState.IsValid)
                {
                return View("AddEditTodo", todo);
            }

            bool titleExists = context.Todos.Any(t =>
                t.Title == todo.Title &&
                t.Id != todo.Id);

            if (titleExists)
            {
                ModelState.AddModelError("Title", "A todo with this title already exists.");
                return View("AddEditTodo", todo);
            }

            try
            {

                if (todo.Id == 0)
                {
                    context.Todos.Add(todo);
                }
                else
                {
                    context.Todos.Update(todo);
                }

                context.SaveChanges();

                TempData["Success"] = "Todo saved successfully.";

                return RedirectToAction("Todos");
            }
            catch (Exception)
            {
                TempData["Error"] = "Something went wrong while saving the todo.";

                return View("AddEditTodo", todo);
            }
        }

        public IActionResult DeleteTodo(int Id)
        {
            try
            {
                var todo = context.Todos.FirstOrDefault(t => t.Id == Id);

                if (todo == null)
                {
                    TempData["Error"] = "Todo not found.";
                }
                else
                {
                    context.Todos.Remove(todo);
                    context.SaveChanges();

                    TempData["Success"] = "Todo deleted successfully.";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to delete todo.";
            }

            return RedirectToAction("Todos");
        }
    }
}