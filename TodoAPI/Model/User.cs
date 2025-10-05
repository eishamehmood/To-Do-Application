using System.Text.Json.Serialization;

namespace TodoAPI.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        [JsonIgnore]
        // Navigation property
        public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
    }


   
}