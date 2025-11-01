using Microsoft.AspNetCore.Mvc;
using MyTodoApi.Models

namespace MyTodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : Controller
    {
        private static List<TodoItem> _todos = new();

        [HttpGet]
        public ActionResult<List<TodoItem>> getAllTodos() => _todos.ToList();

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetByID(int id) => _todos.Find(item => item.ID == id);

        [HttpPost]
        public ActionResult<TodoItem> addTodoItem(TodoItem item)
        {
            _todos.Add(item);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult<TodoItem> updateTodoById(int id)
        {
            TodoItem item = _todos.Find(item => item.ID == id);
            if (item == null) return NotFound();
            item.ID = id;
            return Ok();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteToDo(int id)
        {
            TodoItem item = _todos.Find(item => item.ID == id);
            if (item == null) { return NotFound(); }
            _todos.Remove(item);
            return Ok();
        }
    }
}
