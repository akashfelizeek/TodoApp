using Microsoft.AspNetCore.Mvc;
using MyProject.Models; // 👈 change MyProject to your real project namespace
using System.Text.Json;

namespace MyProject.Controllers   // 👈 same project namespace here
{
    [ApiController]
    [Route("api/[controller]")]   // => api/todo
    public class TodoController : ControllerBase
    {
        // In-memory store (data will reset when app restarts)
        //private static readonly List<TodoItem> Items = new()
        //{
        //    new TodoItem { Id = 1, Title = "Learn ASP.NET Core", IsDone = false },
        //    new TodoItem { Id = 2, Title = "Learn Angular", IsDone = false }
        //};

        //private static int _nextId = 3;

        private readonly string _filePath;

        public TodoController()
        {
            // Data folder inside the running app folder
            var dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDirectory); // create if not exists

            _filePath = Path.Combine(dataDirectory, "todos.json");

            // If file does not exist, create empty JSON array []
            if (!System.IO.File.Exists(_filePath))
            {
                System.IO.File.WriteAllText(_filePath, "[]");
            }
        }

        // Helper: load all todos from JSON file
        private List<TodoItem> LoadTodos()
        {
            var json = System.IO.File.ReadAllText(_filePath);
            var items = JsonSerializer.Deserialize<List<TodoItem>>(json);
            return items ?? new List<TodoItem>();
        }

        // Helper: save all todos to JSON file
        private void SaveTodos(List<TodoItem> items)
        {
            var json = JsonSerializer.Serialize(
                items,
                new JsonSerializerOptions { WriteIndented = true } // pretty JSON
            );
            System.IO.File.WriteAllText(_filePath, json);
        }

        // Helper: get next Id based on max existing Id
        private int GetNextId(List<TodoItem> items)
        {
            if (items.Count == 0) return 1;
            return items.Max(x => x.Id) + 1;
        }

        // GET: api/todo
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            var items = LoadTodos();
            return Ok(items);
        }

        // GET: api/todo/1
        [HttpGet("{id:int}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var items = LoadTodos();
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST: api/todo
        // Body: { "title": "New task", "isDone": false }
        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem newItem)
        {
            if (string.IsNullOrWhiteSpace(newItem.Title))
                return BadRequest("Title is required.");

            var items = LoadTodos();

            newItem.Id = GetNextId(items);
            items.Add(newItem);
            SaveTodos(items);

            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }

        // PUT: api/todo/1
        // Body: { "id": 1, "title": "Updated title", "isDone": true }
        [HttpPut("{id:int}")]
        public ActionResult<TodoItem> Update(int id, TodoItem updated)
        {
            if (string.IsNullOrWhiteSpace(updated.Title))
                return BadRequest("Title is required.");

            var items = LoadTodos();
            var existing = items.FirstOrDefault(x => x.Id == id);

            if (existing == null)
                return NotFound();

            existing.Title = updated.Title;
            existing.IsDone = updated.IsDone;

            SaveTodos(items);
            return Ok(existing);
        }

        // DELETE: api/todo/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var items = LoadTodos();
            var existing = items.FirstOrDefault(x => x.Id == id);

            if (existing == null)
                return NotFound();

            items.Remove(existing);
            SaveTodos(items);

            return NoContent();
        }
    }
}
