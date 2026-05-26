using Microsoft.AspNetCore.Mvc;
using todoApi1.Models;
using todoApi1.Services;

namespace todoApi1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _todoService;

        public TodoController(TodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/todo
        [HttpGet]
        public ActionResult<List<TodoItem>> GetAll()
        {
            var todos = _todoService.GetAll();
            return Ok(todos);
        }

        // GET: api/todo/5
        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = _todoService.GetById(id);

            if (todo == null)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            return Ok(todo);
        }

        // POST: api/todo
        [HttpPost]
        public ActionResult<TodoItem> Create([FromBody] TodoItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
            {
                return BadRequest(new { message = "Title is required" });
            }

            var created = _todoService.Create(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/todo/5
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] TodoItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Title))
            {
                return BadRequest(new { message = "Title is required" });
            }

            var success = _todoService.Update(id, item);

            if (!success)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            return NoContent();
        }

        // DELETE: api/todo/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var success = _todoService.Delete(id);

            if (!success)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            return NoContent();
        }
    }
}