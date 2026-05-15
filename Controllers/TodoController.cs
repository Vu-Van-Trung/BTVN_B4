using Microsoft.AspNetCore.Mvc;
using TodoList.Models;

namespace TodoList.Controllers
{
    public class TodoController : Controller
    {
        // In-memory data store (static để giữ dữ liệu giữa các request)
        private static List<TodoItem> _todos = new List<TodoItem>
        {
            new TodoItem { Id = 1, TenCongViec = "Đi chợ", HoanThanh = false },
            new TodoItem { Id = 2, TenCongViec = "Chơi thể thao", HoanThanh = false },
            new TodoItem { Id = 3, TenCongViec = "Chơi game", HoanThanh = false },
            new TodoItem { Id = 4, TenCongViec = "Học bài", HoanThanh = false },
        };
        private static int _nextId = 5;

        // GET: /Todo
        public IActionResult Index()
        {
            return View(_todos);
        }

        // GET: /Todo/Details/5
        public IActionResult Details(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /Todo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem item)
        {
            if (!ModelState.IsValid) return View(item);

            item.Id = _nextId++;
            _todos.Add(item);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todo/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TodoItem updated)
        {
            if (!ModelState.IsValid) return View(updated);

            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();

            item.TenCongViec = updated.TenCongViec;
            item.HoanThanh = updated.HoanThanh;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todo/Delete/5
        public IActionResult Delete(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Todo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _todos.FirstOrDefault(t => t.Id == id);
            if (item != null) _todos.Remove(item);
            return RedirectToAction(nameof(Index));
        }
    }
}
