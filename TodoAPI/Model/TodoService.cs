namespace TodoAPI.Model 
{ 
    using Microsoft.EntityFrameworkCore;

    public class TodoService
    {
        private readonly AppDbContext _context;

        public TodoService(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<IEnumerable<TodoItem>> GetTodoItems(int userId)
        {
            return await _context.TodoItems
                .Where(t => t.UserId == userId)
                .Include(t => t.User)
                .ToListAsync();
        }

        public async Task<TodoItem> GetTodoItem(int id, int userId)
        {
            return await _context.TodoItems
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task CreateTodoItem(TodoItem todoItem)
        {
            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateTodoItem(int id, int userId, TodoItem updatedTodoItem)
        {
            var existingTodoItem = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (existingTodoItem == null)
            {
                return false;
            }

            existingTodoItem.Title = updatedTodoItem.Title;
            existingTodoItem.Description = updatedTodoItem.Description;
            existingTodoItem.IsCompleted = updatedTodoItem.IsCompleted;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoItem(int id, int userId)
        {
            var todoItem = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (todoItem == null)
            {
                return false;
            }

            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
