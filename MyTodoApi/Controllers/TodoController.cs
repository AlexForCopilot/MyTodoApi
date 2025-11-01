using Microsoft.AspNetCore.Mvc;
using MyTodoApi.Models

namespace MyTodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : Controller
    {
        private static List<TodoItem> _todos = new();
        public IActionResult Index()
        {
            return View();
        }
    }
}
