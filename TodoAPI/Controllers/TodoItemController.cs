using Microsoft.AspNetCore.Mvc;
using TodoAPI.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Authorize]// authorization tag is applied to the controller 

[ApiController]
[Route("api/todos")]
public class TodoItemsController : ControllerBase
{
    private readonly TodoService _repository;

    public TodoItemsController(TodoService todoService)
    {
        _repository = todoService;
    }

    /*// GET /api/todos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItemRequest>>> GetAllTodoItems()
    {
        var todoItems = await _todoService.GetAllTodoItemsAsync();
        return Ok(todoItems);
    }

    // GET /api/todos/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItemRequest>> GetTodoItemById(int id)
    {
        var todoItem = await _todoService.GetTodoItemByIdAsync(id);
        if (todoItem == null)
        {
            return NotFound();
        }
        return Ok(todoItem);
    }

    // POST /api/todos
    // POST /api/todos
    [HttpPost]
    public async Task<ActionResult> AddTodoItem([FromBody] TodoItemRequest newTodoItem)
    {
        if (newTodoItem == null)
        {
            return BadRequest("TodoItem is required.");
        }

        var addedTodoItem = await _todoService.AddTodoItemAsync(newTodoItem.UserId, newTodoItem.Title, newTodoItem.Description, newTodoItem.IsCompleted);

        // No object is returned, only the status
        return CreatedAtAction(nameof(GetTodoItemById), new { id = addedTodoItem.Id }, (object)null);
    }


    // PUT /api/todos/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateTodoItem(int id, [FromBody] TodoItemRequest updatedTodoItem)
    {
        if (updatedTodoItem == null)
        {
            return BadRequest("Updated TodoItem is required.");
        }

        try
        {
            await _todoService.UpdateTodoItemAsync(id, updatedTodoItem.UserId, updatedTodoItem.Title, updatedTodoItem.Description, updatedTodoItem.IsCompleted);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // DELETE /api/todos/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTodoItem(int id)
    {
        try
        {
            await _todoService.DeleteTodoItemAsync(id); // Assuming userId = 0 for now, replace with actual logic.
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }*/




    // Helper method to extract a specific claim value from the authenticated user's token
    private string GetUserClaim(string claimType)
    {
        var claim = User.FindFirst(claimType);
        return claim?.Value;
    }

    // GET: /api/todos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems()
    {
        try
        {
            var userIdClaim = GetUserClaim(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("User ID claim is missing.");
            }

            int userId = int.Parse(userIdClaim);
            var todoItems = await _repository.GetTodoItems(userId);

            return Ok(todoItems);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // GET: /api/todos/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(int id)
    {
        try
        {
            var userIdClaim = GetUserClaim(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("User ID claim is missing.");
            }

            int userId = int.Parse(userIdClaim);
            var todoItem = await _repository.GetTodoItem(id, userId);

            if (todoItem == null)
            {
                return NotFound("To-Do item not found.");
            }

            return Ok(todoItem);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // POST: /api/todos
    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoItem)
    {
        try
        {
            var userIdClaim = GetUserClaim(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("User ID claim is missing.");
            }

            todoItem.UserId = int.Parse(userIdClaim);
            await _repository.CreateTodoItem(todoItem);

            return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // PUT: /api/todos/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(int id, TodoItem todoItem)
    {
        try
        {
            var userIdClaim = GetUserClaim(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("User ID claim is missing.");
            }

            int userId = int.Parse(userIdClaim);

            if (id != todoItem.Id)
            {
                return BadRequest("Task ID does not match.");
            }

            var result = await _repository.UpdateTodoItem(id, userId, todoItem);
            if (!result)
            {
                return NotFound("To-Do item not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // DELETE: /api/todos/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(int id)
    {
        try
        {
            var userIdClaim = GetUserClaim(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("User ID claim is missing.");
            }

            int userId = int.Parse(userIdClaim);

            var result = await _repository.DeleteTodoItem(id, userId);
            if (!result)
            {
                return NotFound("To-Do item not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }
}
