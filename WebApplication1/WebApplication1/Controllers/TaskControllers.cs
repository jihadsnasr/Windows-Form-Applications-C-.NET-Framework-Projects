namespace WebApplication1.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System.Linq;

    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(TaskStore.Tasks);
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            TaskStore.Tasks.Add(task);
            return Ok(task);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TaskItem updated)
        {
            var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return NotFound();

            task.Name = updated.Name;

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return NotFound();

            TaskStore.Tasks.Remove(task);

            return Ok();
        }
    }
}
